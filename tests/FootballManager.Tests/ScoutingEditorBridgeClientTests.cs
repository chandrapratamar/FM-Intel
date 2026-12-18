using System.Net;
using System.Text;
using System.Web;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Clients;
using FootballManager.Infrastructure.Constants;
using Mapster;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FootballManager.Tests;

public class ScoutingEditorBridgeClientTests
{
    [Theory]
    [InlineData(HttpStatusCode.BadRequest)]
    [InlineData(HttpStatusCode.ServiceUnavailable)]
    public async Task Looking_up_a_player_ignores_a_rejected_focus_pool_only(HttpStatusCode poolStatus)
    {
        new Infrastructure.Mappings.MappingConfig().Register(TypeAdapterConfig.GlobalSettings);
        using var http = new HttpClient(new ScoutingHandler(poolStatus)) { BaseAddress = new Uri("http://localhost:5121") };
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(GameBridge.HttpClientName).Returns(http);
        var bridge = new GameBridge(factory, NullLogger<GameBridge>.Instance);
        var scouting = Substitute.For<IScoutingGameClient>();
        scouting.GetFocusesAsync(Arg.Any<CancellationToken>()).Returns(
            new List<RecruitmentFocus> { new() { Id = 31, Name = "Stale focus" } });
        var searchPositions = new SearchPositions();
        searchPositions.Remember([42]);
        var database = new DatabaseSearchBridgeClient(bridge, new SearchedRecords());
        var places = new CompetitionPlaces();
        var teams = new TeamsBridgeClient(bridge, new GameVocabulary(bridge), database, places);
        var editor = new ScoutingEditorBridgeClient(bridge, scouting, new RemovedFocusLog(), searchPositions,
            database, teams, places);

        if (poolStatus == HttpStatusCode.ServiceUnavailable)
        {
            await Assert.ThrowsAsync<GameUnavailableException>(() => editor.FindPlayersAsync([42]));
            return;
        }

        var players = await editor.FindPlayersAsync([42]);
        Assert.Equal("Search result", players[42].Name);
    }

    private sealed class ScoutingHandler(HttpStatusCode poolStatus) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var query = HttpUtility.ParseQueryString(request.RequestUri!.Query);
            if (query["list"]?.StartsWith(ScoutingConstants.Focuses + "[", StringComparison.Ordinal) == true)
            {
                return Task.FromResult(new HttpResponseMessage(poolStatus) { Content = new StringContent("Focus pool unavailable.") });
            }

            var body = query["base"] == ScoutingConstants.PersonSearch + "[0]"
                ? """{"values":{"UniqueId":42,"Name":"Search result"}}"""
                : """{"items":[]}""";
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(body, Encoding.UTF8, "application/json")
            });
        }
    }
}
