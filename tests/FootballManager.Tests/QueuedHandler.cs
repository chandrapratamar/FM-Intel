using System.Collections.Concurrent;
using System.Net;
using System.Text;

namespace FootballManager.Tests;

/// <summary>
/// Answers the plugin's record reads with the next of the given records and its list reads ("list=") with the next of
/// the given lists, the last one again once they run out: a game whose answers change between reads, read in any order.
/// </summary>
public sealed class QueuedHandler(string[] records, string[] lists) : HttpMessageHandler
{
    private readonly ConcurrentDictionary<bool, int> _answered = new();

    public int RecordReads => _answered.GetValueOrDefault(false);
    public int ListReads => _answered.GetValueOrDefault(true);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var isList = request.RequestUri?.Query.Contains("list=", StringComparison.Ordinal) == true;
        var answers = isList ? lists : records;
        var index = _answered.AddOrUpdate(isList, 1, (_, count) => count + 1) - 1;

        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(answers[Math.Min(index, answers.Length - 1)], Encoding.UTF8, "application/json")
        });
    }
}
