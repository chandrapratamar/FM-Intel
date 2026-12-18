using System.Text.Json;
using FootballManager.Api.Responses.Scouting;
using FootballManager.Domain.Scouting;
using FootballManager.Infrastructure.Dtos.Scouting;
using Mapster;

namespace FootballManager.Tests;

public class ScoutedPlayerMappingTests
{
    [Theory]
    [InlineData(1866, 1866)]
    [InlineData(0, null)]
    [InlineData(null, null)]
    public void Maps_the_club_id_alongside_the_localized_club_name(int? clubId, int? expected)
    {
        var config = new TypeAdapterConfig();
        new Infrastructure.Mappings.MappingConfig().Register(config);
        new Api.Mappings.MappingConfig().Register(config);
        var dto = JsonSerializer.Deserialize<BridgeScoutedPlayerDto>(JsonSerializer.Serialize(
            new Dictionary<string, object?>
            {
                ["UniqueId"] = 12078577,
                ["Name"] = "Emmanuel Agbadou",
                ["Club.Name"] = "Beşiktaş",
                ["Club.UniqueId"] = clubId
            }))!;

        var response = dto.Adapt<ScoutedPlayer>(config).Adapt<ScoutedPlayerResponse>(config);

        Assert.Equal(expected, response.ClubId);
        Assert.Equal("Beşiktaş", response.Club);
    }
}
