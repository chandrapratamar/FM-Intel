using System.ComponentModel;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class InboxTools
{
    [McpServerTool(Name = "get_inbox")]
    [Description("Get the user's inbox from their running Football Manager 27 save, read live from the game, newest " +
                 "first: staff reports (injuries, fitness tests, training, scouting, opposition reports), the board, " +
                 "players asking to talk, press conferences, and press articles the staff forward. For each message: " +
                 "its id, date and time, sender, title, subtitle (what it's about), body, whether it's been read, and " +
                 "flags the game sets: isImportant, isPriority, canReply (the game offers answers to pick in the " +
                 "message, see answer_message), hasReplied, mustReply (the game won't move on to the next day until " +
                 "it's answered), isForwarded (a press article; source is where it was published). Also the " +
                 "inbox's total and how many are unread. Text is in the game's display language. This only reads: " +
                 "it doesn't mark anything as read. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetInbox(
        IHttpClientFactory httpFactory,
        [Description("Only the unread messages.")]
        bool unreadOnly = false,
        [Description("At most this many messages (1-100), 20 by default. A message is about 300 bytes, more with articles.")]
        int? limit = null,
        [Description("Skip this many of the newest, to page back through older messages.")]
        int skip = 0,
        [Description("Include the text of the press articles staff forward (about 1 KB each).")]
        bool includeArticles = false)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var query = $"unreadOnly={unreadOnly.ToString().ToLowerInvariant()}" +
                    (limit is { } max ? $"&limit={max}" : string.Empty) +
                    $"&skip={skip}" +
                    $"&includeArticles={includeArticles.ToString().ToLowerInvariant()}";

        var response = await http.GetAsync($"/api/v1/inbox?{query}");
        return await response.ReadContentOrError();
    }

    // Only answers the game sends as the message's reply go from here. One that opens a screen (the squad registration,
    // a contract offer, the first-team players lent to the U19s) needs that screen worked through, which no tool does
    // yet. So a message the game waits on whose answers all open screens holds up an agent playing on its own until
    // the user answers it in the game. Each screen would take a tool of its own, as set_tactic does for tactics: add
    // them as such messages come up. A reply sent may also start a follow-up in the game (another question, a
    // conversation), which shows as hasReplied staying false.
    [McpServerTool(Name = "answer_message")]
    [Description("Answer a message of the user's inbox in the running game, as a click on one of its answers would. " +
                 "Without an answer, lists the message's answers: each with its number, the game's label, the question " +
                 "the game asks before sending it, and its kind: Reply is sent by this tool; OpensScreen opens one of " +
                 "the game's screens (the squad registration, a contract offer), which the user does in the game; " +
                 "Other isn't sent from here. Also whether the game waits for an answer before moving on to the next " +
                 "day (mustReply; get_inbox flags those messages). With an answer, a dry run by default that checks it " +
                 "can be sent. Show the user the message and the answer, and only call again with apply=true once they " +
                 "have agreed. Some answers change things for good: handing a duty over to a member of staff, taking a " +
                 "player off the shortlist, confirming the registered squad. Whether apply=true writes is the user's " +
                 "setting, not yours: by default their AI client asks them to confirm, and nothing is sent without " +
                 "their yes; they can also turn changes off, or let them through for an agent playing on its own. " +
                 "Once sent, the answer comes back with what the game says came of it (reply), in its display " +
                 "language. Refused while a match is being played. Fails with a 404 when the inbox has no message " +
                 "with that id.")]
    public static async Task<string> AnswerMessage(
        ModelContextProtocol.Server.McpServer server,
        IHttpClientFactory httpFactory,
        WritePermission permission,
        [Description("The message's id, from get_inbox.")]
        int messageId,
        [Description("The answer's number, from the list of the message's answers. Leave it out to list them.")]
        int? answer = null,
        [Description("False (the default) only checks. True sends the answer: only once the user has agreed.")]
        bool apply = false,
        CancellationToken cancellationToken = default)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        if (answer is not { } number)
        {
            var answers = await http.GetAsync($"/api/v1/inbox/{messageId}/answers", cancellationToken);
            return await answers.ReadContentOrError();
        }

        // The dry run, read again just before sending: the user is asked about the answer the game holds now.
        var plan = await http.PostAsJsonAsync($"/api/v1/inbox/{messageId}/answer?apply=false", new { answer = number }, cancellationToken);

        if (!apply || !plan.IsSuccessStatusCode)
        {
            return await plan.ReadContentOrError();
        }

        var refusal = await permission.RefusalAsync(
            new ElicitedConfirmation(server), await QuestionAsync(plan, cancellationToken), cancellationToken);

        if (refusal is not null)
        {
            return JsonSerializer.Serialize(new { applied = false, refused = refusal });
        }

        var sent = await http.PostAsJsonAsync($"/api/v1/inbox/{messageId}/answer?apply=true", new { answer = number }, cancellationToken);
        return await sent.ReadContentOrError();
    }

    // A long message is cut there in the question: its title and first lines say what it's about.
    private const int BodyShown = 300;

    // The question stands on its own, for a user who hasn't followed the conversation: which message (who, when, what
    // it says), the answer, and the question the game would ask itself, all as the game words them.
    private static async Task<string> QuestionAsync(HttpResponseMessage plan, CancellationToken cancellationToken)
    {
        var planned = JsonNode.Parse(await plan.Content.ReadAsStringAsync(cancellationToken));
        var title = planned?["title"]?.GetValue<string>();
        var sender = planned?["sender"]?.GetValue<string>();
        var date = planned?["date"]?.GetValue<string>();
        var body = planned?["body"]?.GetValue<string>();
        var text = planned?["answer"]?["text"]?.GetValue<string>();
        var confirmation = planned?["answer"]?["confirmation"]?.GetValue<string>();

        var from = string.Join(", ", new[] { sender, date }.Where(part => part is not null));
        var lines = new List<string>
        {
            "Football Manager: send this answer to a message in your inbox?",
            string.Empty,
            $"Message{(from.Length == 0 ? string.Empty : $" ({from})")}: \"{title}\""
        };

        if (body is not null)
        {
            lines.Add(body.Length > BodyShown ? $"{body[..BodyShown]}…" : body);
        }

        lines.Add(string.Empty);
        lines.Add($"Answer: \"{text}\"");

        if (confirmation is not null)
        {
            lines.Add($"The game asks first: {confirmation}");
        }

        return string.Join('\n', lines);
    }
}
