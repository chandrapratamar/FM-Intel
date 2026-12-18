using FootballManager.Api.Responses.Tactics;
using FootballManager.Application.Exceptions;
using FootballManager.Application.Interfaces;
using FootballManager.Application.ResultErrors;
using FootballManager.Application.Services;
using FootballManager.Domain.Players;
using FootballManager.Domain.Tactics;
using Mapster;
using NSubstitute;
using NSubstitute.ExceptionExtensions;

namespace FootballManager.Tests;

public class SquadDepthTests
{
    private readonly ITacticsGameClient _tacticsClient = Substitute.For<ITacticsGameClient>();
    private readonly ISquadGameClient _squadClient = Substitute.For<ISquadGameClient>();
    private readonly TacticsService _service;

    public SquadDepthTests()
    {
        _service = new TacticsService(_tacticsClient, _squadClient);
    }

    [Fact]
    public async Task Active_slot_returns_both_phases_deduplicating_role_fit_calls_and_enriching_candidates()
    {
        _tacticsClient.GetTacticsAsync(Arg.Any<CancellationToken>()).Returns(TwoSlotTactics());
        _squadClient.GetSquadAsync(
                Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), false, false, false, Arg.Any<CancellationToken>())
            .Returns(SampleSquad());

        _tacticsClient.GetRoleFitAsync(PitchPosition.GK, true, Arg.Any<CancellationToken>()).Returns(GkRoleFit(true));
        _tacticsClient.GetRoleFitAsync(PitchPosition.GK, false, Arg.Any<CancellationToken>()).Returns(GkRoleFit(false));
        _tacticsClient.GetRoleFitAsync(PitchPosition.DC, true, Arg.Any<CancellationToken>()).Returns(DcRoleFit(true));
        _tacticsClient.GetRoleFitAsync(PitchPosition.DC, false, Arg.Any<CancellationToken>()).Returns(DcRoleFit(false));

        var result = await _service.GetSquadDepthAsync(slot: null, top: 2);

        Assert.True(result.IsSuccess);
        var depth = result.Value;
        Assert.Equal(1, depth.Slot);
        Assert.True(depth.IsActive);
        Assert.True(depth.OutOfPossessionIncluded);
        Assert.Null(depth.Note);
        Assert.Equal("4-2-3-1", depth.InPossessionFormation);
        Assert.Equal("4-4-1-1", depth.OutOfPossessionFormation);
        Assert.Equal(3, depth.Positions.Count);

        // DCL and DCR share PitchPosition.DC, so GetRoleFitAsync(DC, true) and (DC, false) are each called once.
        await _tacticsClient.Received(1).GetRoleFitAsync(PitchPosition.DC, true, Arg.Any<CancellationToken>());
        await _tacticsClient.Received(1).GetRoleFitAsync(PitchPosition.DC, false, Arg.Any<CancellationToken>());

        var dcl = depth.Positions[1];
        Assert.Equal("DCL", dcl.InPossession!.Position!.Code);
        Assert.Equal(2, dcl.InPossession.Candidates.Count);
        Assert.Equal("Callum Doyle", dcl.InPossession.Candidates[0].Name);
        Assert.True(dcl.InPossession.Candidates[0].IsStarter);
        Assert.Equal(1, dcl.InPossession.Candidates[0].LineupIndex);
        Assert.True(dcl.InPossession.Candidates[0].IsAvailable);

        var goes = dcl.InPossession.Candidates[1];
        Assert.Equal("Wouter Goes", goes.Name);
        Assert.True(goes.IsInjured);
        Assert.False(goes.IsAvailable);
        Assert.Contains("Injured: Knee", goes.AvailabilityIssues);

        var dcrOut = depth.Positions[2].OutOfPossession!;
        Assert.Equal("StoppingCentreBack", dcrOut.RoleKey);
        Assert.Equal("Flavien-Enzo Boyomo", dcrOut.Candidates[0].Name);
        Assert.Equal("Max Cleworth", dcrOut.Candidates[1].Name);
        Assert.False(dcrOut.Candidates[1].IsAvailable);
        Assert.Contains("On loan: Blackburn", dcrOut.Candidates[1].AvailabilityIssues);
    }

    [Fact]
    public async Task Inactive_slot_reads_in_possession_by_abbreviation_without_out_of_possession()
    {
        _tacticsClient.GetTacticsAsync(Arg.Any<CancellationToken>()).Returns(TwoSlotTactics());
        _squadClient.GetSquadAsync(
                Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), false, false, false, Arg.Any<CancellationToken>())
            .Returns(SampleSquad());

        _tacticsClient.GetRoleFitAsync(PitchPosition.GK, true, Arg.Any<CancellationToken>()).Returns(GkRoleFit(true));
        _tacticsClient.GetRoleFitAsync(PitchPosition.DC, true, Arg.Any<CancellationToken>()).Returns(DcRoleFit(true));

        var result = await _service.GetSquadDepthAsync(slot: 2, top: 2);

        Assert.True(result.IsSuccess);
        var depth = result.Value;
        Assert.Equal(2, depth.Slot);
        Assert.False(depth.IsActive);
        Assert.False(depth.OutOfPossessionIncluded);
        Assert.NotNull(depth.Note);

        await _tacticsClient.DidNotReceive().GetRoleFitAsync(Arg.Any<PitchPosition>(), false, Arg.Any<CancellationToken>());

        var dcl = depth.Positions[1];
        Assert.Equal("DCL", dcl.InPossession!.Position!.Code);
        Assert.Equal("WideCentreBack", dcl.InPossession.RoleKey);
        Assert.Equal("WCB", dcl.InPossession.RoleShortName);
        Assert.Null(dcl.OutOfPossession);
        Assert.Equal("Callum Doyle", dcl.InPossession.Candidates[0].Name);
    }

    // As a French game writes an inactive slot's positions: "GB (GB)" for GK, "DCG (DCE)" for a wide centre-back on the
    // left. They can't be placed yet, so the note names them instead of the positions looking empty.
    [Fact]
    public async Task An_inactive_slot_written_in_another_language_names_the_positions_it_cant_read()
    {
        var tactics = TwoSlotTactics();
        tactics.Slots[1].Lineup[0].InPossession = "GB (GB)";
        tactics.Slots[1].Lineup[1].InPossession = "DCG (DCE)";
        _tacticsClient.GetTacticsAsync(Arg.Any<CancellationToken>()).Returns(tactics);
        _squadClient.GetSquadAsync(
                Arg.Any<IReadOnlyCollection<AttributeDefinition>>(), false, false, false, Arg.Any<CancellationToken>())
            .Returns(SampleSquad());

        var depth = (await _service.GetSquadDepthAsync(slot: 2, top: 2)).Value;

        Assert.Contains("2 of 2 positions couldn't be read from the game's labels (GB (GB), DCG (DCE))", depth.Note);
        Assert.All(depth.Positions, position => Assert.Empty(position.InPossession!.Candidates));
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(4, 3)]
    [InlineData(3, 3)]
    [InlineData(1, 0)]
    [InlineData(1, 41)]
    public async Task Invalid_slot_or_top_returns_validation_error(int slot, int top)
    {
        _tacticsClient.GetTacticsAsync(Arg.Any<CancellationToken>()).Returns(TwoSlotTactics());

        var result = await _service.GetSquadDepthAsync(slot, top);

        Assert.True(result.IsFailed);
        Assert.IsType<ValidationError>(result.Errors[0]);
    }

    [Fact]
    public async Task Game_unavailable_returns_game_unavailable_error()
    {
        _tacticsClient.GetTacticsAsync(Arg.Any<CancellationToken>()).ThrowsAsync(new GameUnavailableException("closed"));

        var result = await _service.GetSquadDepthAsync();

        Assert.True(result.IsFailed);
        Assert.IsType<GameUnavailableError>(result.Errors[0]);
    }

    [Fact]
    public void Mapster_maps_squad_depth_ratings_positions_and_omits_empty_issues()
    {
        var config = new TypeAdapterConfig();
        new Api.Mappings.MappingConfig().Register(config);

        var depth = new SquadDepth
        {
            Slot = 1,
            Name = "Main",
            IsActive = true,
            OutOfPossessionIncluded = true,
            Positions =
            [
                new LineupDepthSlot
                {
                    Index = 1,
                    StarterId = 10,
                    StarterName = "Doyle",
                    InPossession = new PhaseDepth
                    {
                        Position = new TacticalPosition(PitchPosition.DC, PositionSide.Left),
                        RoleKey = "BallPlayingCentreBack",
                        Role = "Ball-Playing Centre-Back",
                        RoleShortName = "BPD",
                        Candidates =
                        [
                            new DepthCandidate
                            {
                                PlayerId = 10,
                                Name = "Doyle",
                                Rating = new Rating(15, 17),
                                Condition = 92,
                                MatchSharpness = 100,
                                IsAvailable = true,
                                IsStarter = true,
                                LineupIndex = 1
                            }
                        ]
                    }
                }
            ]
        };

        var response = depth.BuildAdapter(config).AdaptToType<SquadDepthResponse>();

        var candidate = response.Positions[0].InPossession!.Candidates[0];
        Assert.Equal("DCL", response.Positions[0].InPossession!.Position);
        Assert.Equal("15-17", candidate.Rating);
        Assert.Null(candidate.AvailabilityIssues);
    }

    private static TeamTactics TwoSlotTactics() => new()
    {
        TeamName = "Wrexham",
        Active = new ActiveTactic
        {
            InPossessionFormation = "4-2-3-1",
            OutOfPossessionFormation = "4-4-1-1",
            Lineup =
            [
                new LineupPosition
                {
                    Index = 0,
                    PlayerId = 1,
                    PlayerName = "Antonio Sivera",
                    InPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.GK),
                        RoleKey = "Goalkeeper",
                        Role = "Goalkeeper",
                        RoleShortName = "GK"
                    },
                    OutOfPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.GK),
                        RoleKey = "Goalkeeper",
                        Role = "Goalkeeper",
                        RoleShortName = "GK"
                    }
                },
                new LineupPosition
                {
                    Index = 1,
                    PlayerId = 2,
                    PlayerName = "Callum Doyle",
                    InPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.DC, PositionSide.Left),
                        RoleKey = "BallPlayingCentreBack",
                        Role = "Ball-Playing Centre-Back",
                        RoleShortName = "BPD"
                    },
                    OutOfPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.DC, PositionSide.Left),
                        RoleKey = "CentreBack",
                        Role = "Centre-Back",
                        RoleShortName = "CB"
                    }
                },
                new LineupPosition
                {
                    Index = 2,
                    PlayerId = 3,
                    PlayerName = "Flavien-Enzo Boyomo",
                    InPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.DC, PositionSide.Right),
                        RoleKey = "CentreBack",
                        Role = "Centre-Back",
                        RoleShortName = "CB"
                    },
                    OutOfPossession = new PositionAssignment
                    {
                        Position = new TacticalPosition(PitchPosition.DC, PositionSide.Right),
                        RoleKey = "StoppingCentreBack",
                        Role = "Stopping Centre-Back",
                        RoleShortName = "SCB"
                    }
                }
            ]
        },
        Slots =
        [
            new TacticSlot { Slot = 1, Name = "Main", IsActive = true },
            new TacticSlot
            {
                Slot = 2,
                Name = "Back 3",
                IsActive = false,
                Lineup =
                [
                    new SlotPosition { Index = 0, InPossession = "GK (GK)", PlayerId = 1, PlayerName = "Antonio Sivera" },
                    new SlotPosition { Index = 1, InPossession = "DCL (WCB)", PlayerId = 2, PlayerName = "Callum Doyle" }
                ]
            }
        ]
    };

    private static Squad SampleSquad() => new()
    {
        TeamName = "Wrexham",
        Players =
        [
            new Player { Id = 1, Name = "Antonio Sivera", Condition = 98, MatchSharpness = 100 },
            new Player { Id = 2, Name = "Callum Doyle", Condition = 87, MatchSharpness = 100 },
            new Player { Id = 3, Name = "Flavien-Enzo Boyomo", Condition = 80, MatchSharpness = 100 },
            new Player
            {
                Id = 4,
                Name = "Wouter Goes",
                IsInjured = true,
                MatchSharpness = 84,
                Statuses = [new PlayerStatus { Key = "InjuredNotInTraining", Label = "Injured", Detail = "Knee" }]
            },
            new Player
            {
                Id = 5,
                Name = "Max Cleworth",
                Condition = 92,
                MatchSharpness = 95,
                Statuses = [new PlayerStatus { Key = "OnLoanTo", Label = "On loan", Detail = "Blackburn" }]
            }
        ]
    };

    private static RoleFit GkRoleFit(bool inPossession) => new()
    {
        Position = PitchPosition.GK,
        InPossession = inPossession,
        Roles =
        [
            new RoleCandidates
            {
                Key = "Goalkeeper",
                Role = "Goalkeeper",
                ShortName = "GK",
                Players = [new PlayerRoleRating { PlayerId = 1, Name = "Antonio Sivera", Rating = new Rating(16, 16) }]
            }
        ]
    };

    private static RoleFit DcRoleFit(bool inPossession) => new()
    {
        Position = PitchPosition.DC,
        InPossession = inPossession,
        Roles =
        [
            new RoleCandidates
            {
                Key = "BallPlayingCentreBack",
                Role = "Ball-Playing Centre-Back",
                ShortName = "BPD",
                Players =
                [
                    new PlayerRoleRating { PlayerId = 4, Name = "Wouter Goes", Rating = new Rating(15, 15) },
                    new PlayerRoleRating { PlayerId = 2, Name = "Callum Doyle", Rating = new Rating(16, 16) }
                ]
            },
            new RoleCandidates
            {
                Key = inPossession ? "CentreBack" : "StoppingCentreBack",
                Role = inPossession ? "Centre-Back" : "Stopping Centre-Back",
                ShortName = inPossession ? "CB" : "SCB",
                Players =
                [
                    new PlayerRoleRating { PlayerId = 5, Name = "Max Cleworth", Rating = new Rating(14, 14) },
                    new PlayerRoleRating { PlayerId = 3, Name = "Flavien-Enzo Boyomo", Rating = new Rating(17, 17) }
                ]
            },
            new RoleCandidates
            {
                Key = "WideCentreBack",
                Role = "Wide Centre-Back",
                ShortName = "WCB",
                Players = [new PlayerRoleRating { PlayerId = 2, Name = "Callum Doyle", Rating = new Rating(16, 16) }]
            }
        ]
    };
}
