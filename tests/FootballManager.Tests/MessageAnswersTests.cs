using System.Text.Json;
using System.Web;
using FootballManager.Application.Exceptions;
using FootballManager.Domain.Messages;
using FootballManager.Infrastructure.Clients;
using Mapster;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FootballManager.Tests;

// A message's answers as the plugin reads them off its conversation, and an answer sent as a click on it sends it.
public class MessageAnswersTests
{
    private const string Events = """{ "FM.GamePlugin.InteropEventIDs": { "EventFmxNewsResponseAction": 27, "EventFmxDoAction": 44 } }""";

    // As the game lists them, in French: a header, a reply asking to confirm, a screen to open, and another event.
    private const string Message = """
        { "values": {
          "UniqueId": 2803123, "NewsTitleString": "Mise à jour des recherches", "NewsPersonSender.Name": "Ronan Jones",
          "NewsHasResponded": false, "LatestResponseString": "", "SpeakTo.Actions.HasRequiredAction": true,
          "SpeakTo.Actions.ActionsForButtonsList": [
            { "ActionTitle": "Actions", "IsHeader": true, "Event": 0 },
            { "ActionTitle": "Déléguer à Ronan Jones", "Event": 27, "ConfirmationDialogData": { "Description": "Êtes-vous sûr ?" } },
            { "ActionTitle": "Voir joueurs recommandés", "Event": 0, "IsOpenPanelAction": true, "IsNewsActionButton": true },
            { "ActionTitle": "Autre chose", "Event": 44 } ] } }
        """;

    static MessageAnswersTests()
    {
        // The client maps through the global settings, as the API registers them.
        new Infrastructure.Mappings.MappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task Answers_keep_the_games_numbers_and_only_the_reply_event_is_a_reply()
    {
        var message = await Client(new EndpointHandler(new() { ["/enums"] = Events, ["/get"] = Message })).GetAnswersAsync(2803123);

        Assert.NotNull(message);
        Assert.True(message.MustReply);
        Assert.Null(message.Reply);
        Assert.Equal(
            [(2, AnswerKind.Reply), (3, AnswerKind.OpensScreen), (4, AnswerKind.Other)],
            message.Answers.Select(answer => (answer.Number, answer.Kind)));
        Assert.Equal("Êtes-vous sûr ?", message.Answers[0].Confirmation);
    }

    [Fact]
    public async Task A_message_the_inbox_doesnt_hold_is_none()
    {
        var message = await Client(new EndpointHandler(new() { ["/enums"] = Events, ["/get"] = null })).GetAnswersAsync(123);

        Assert.Null(message);
    }

    [Fact]
    public async Task A_message_the_game_leaves_pending_twice_is_not_taken_for_one_without_answers()
    {
        var game = new EndpointHandler(new() { ["/enums"] = Events, ["/get"] = """{ "values": {}, "pending": ["UniqueId"] }""" });

        await Assert.ThrowsAsync<GameUnavailableException>(() => Client(game).GetAnswersAsync(2800625));
        Assert.Equal(2, game.Requests.Count(request => request.RequestUri!.AbsolutePath == "/get"));
    }

    [Fact]
    public async Task An_answer_goes_to_the_messages_conversation_with_its_buttons_own_values()
    {
        var game = new EndpointHandler(new() { ["/native"] = "{}" });

        await Client(game).SendAnswerAsync(2808319, answerNumber: 2);

        var sent = Assert.Single(game.Requests);
        var query = HttpUtility.ParseQueryString(sent.RequestUri!.Query);
        var reply = JsonDocument.Parse(query["data"]!).RootElement;

        Assert.Equal(HttpMethod.Post, sent.Method);
        Assert.Equal("HumanPortalFilteredMessages[UniqueId=2808319].SpeakTo", query["base"]);
        Assert.Equal(("EventFmxNewsResponseAction", "none", "true"), (query["event"], query["template"], query["confirm"]));
        Assert.Equal("@Actions.PrimaryNpcWithActions.NPC", reply.GetProperty("NPC").GetString());
        Assert.Equal("@Actions.ActionsForButtonsList[1].ActionResponseId", reply.GetProperty("ActionResponseId").GetString());
        Assert.Equal("@Actions.ActionsForButtonsList[1].ActionData", reply.GetProperty("ActionData").GetString());
    }

    private static InboxBridgeClient Client(HttpMessageHandler game)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(GameBridge.HttpClientName).Returns(_ => new HttpClient(game) { BaseAddress = new Uri("http://localhost:5121") });
        var bridge = new GameBridge(factory, NullLogger<GameBridge>.Instance);
        return new InboxBridgeClient(bridge, new GameVocabulary(bridge));
    }
}
