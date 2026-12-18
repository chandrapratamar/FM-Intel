using System.Net;
using System.Text;

namespace FootballManager.Tests;

/// <summary>
/// Answers each plugin endpoint (/get, /enums, /native, ...) with its own body, 404 for the others, and keeps what was
/// sent. A null body answers 400 with the plugin's reason, as it refuses a query.
/// </summary>
public sealed class EndpointHandler(Dictionary<string, string?> bodies) : HttpMessageHandler
{
    public List<HttpRequestMessage> Requests { get; } = [];

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request);

        if (!bodies.TryGetValue(request.RequestUri!.AbsolutePath, out var body))
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        }

        return Task.FromResult(body is null
            ? new HttpResponseMessage(HttpStatusCode.BadRequest) { Content = new StringContent("The plugin refused it.") }
            : new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/json") });
    }
}
