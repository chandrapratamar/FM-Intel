using ModelContextProtocol.Protocol;

namespace McpServer;

// Asks through MCP elicitation: the client shows the question to the user and sends back their answer; the agent
// never sees the question nor gives the answer.
public sealed class ElicitedConfirmation(ModelContextProtocol.Server.McpServer server) : IUserConfirmation
{
    public bool CanAsk => server.ClientCapabilities?.Elicitation is not null;

    public async Task<bool> ConfirmAsync(string question, CancellationToken cancellationToken)
    {
        // Nothing to fill in: accepting the question is the yes.
        var answer = await server.ElicitAsync(
            new ElicitRequestParams
            {
                Message = question,
                RequestedSchema = new ElicitRequestParams.RequestSchema()
            },
            cancellationToken);

        return answer.IsAccepted;
    }
}
