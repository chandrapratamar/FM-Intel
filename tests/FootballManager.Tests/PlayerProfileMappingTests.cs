using System.Text.Json;
using FootballManager.Api.Responses.Players;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Competitions;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Dtos.Scouting;
using FootballManager.Infrastructure.Dtos.Tactics;
using FootballManager.Infrastructure.Mappings;
using Mapster;

namespace FootballManager.Tests;

public class PlayerProfileMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public PlayerProfileMappingTests()
    {
        new Infrastructure.Mappings.MappingConfig().Register(_config);
        new Api.Mappings.MappingConfig().Register(_config);
    }

    [Fact]
    public void Maps_scouted_external_player_with_traits_footedness_stats_and_report()
    {
        var keys = new TacticKeys
        {
            Styles = new Dictionary<long, string>(),
            Mentalities = new Dictionary<long, string>(),
            Formations = new Dictionary<long, string>(),
            InPossessionRoles = new Dictionary<ulong, string> { [64UL] = "BallPlayingCentreBack" },
            OutOfPossessionRoles = new Dictionary<ulong, string> { [128UL] = "CentreBackOutOfPossession" }
        };

        var statusKeys = new Dictionary<long, string> { [1] = "Wanted" };

        var dto = new BridgePlayerProfileDto
        {
            Id = 84161623,
            Name = "Aurele Amenda",
            Age = 25,
            DateOfBirth = "2003-07-31",
            Height = 197,
            Club = "Coventry",
            ClubId = 639,
            Nation = "Switzerland",
            Nationalities = "Switzerland, Cameroon",
            HomeGrown = "Trained in Switzerland",
            Positions = "D (C)",
            NaturalPosition = "DC",
            Footedness = new BridgeFootednessDto
            {
                PreferredFoot = 3,
                PreferredFootString = "Right",
                LeftFootedness = 11,
                RightFootedness = 20
            },
            Personality = "Fairly Professional",
            MediaDescription = "Centre-back",
            MediaHandling = "Media-friendly",
            Traits =
            [
                new BridgePlayerTraitDto { Text = "Stays Back At All Times", Hint = "Holds his position." },
                new BridgePlayerTraitDto { Text = "Tries Long Range Passes", Hint = "Looks for long passes." }
            ],
            InternationalCaps = 16,
            InternationalGoals = 0,
            CareerAppearances = 172,
            CareerGoals = 2,
            CareerLeagueAppearances = 165,
            CareerLeagueGoals = 2,
            BestPosition = 4UL,
            BestRole = 64UL,
            BestOutOfPossessionRole = 128UL,
            Grade = 7,
            GradeLabel = "Very Good",
            Recommendation = "Would be a very good signing.",
            AbilityStars = new BridgeRatingDto { MinValue = 12, MaxValue = 12 },
            PotentialStars = new BridgeRatingDto { MinValue = 14, MaxValue = 16 },
            Knowledge = new BridgeKnowledgeDto { ActualValue = 5, MaxValue = 5, Text = "Extensive" },
            MinValue = "$40M",
            MaxValue = "$40M",
            MinWage = new BridgeSortedValueDto { DisplayValue = "$110K p/w" },
            MaxWage = new BridgeSortedValueDto { DisplayValue = "$125K p/w" },
            IsShortlisted = true,
            IsBeingScouted = false,
            DaysSinceLastScouted = new BridgeSortedValueDto { SortValue = 12 },
            Statuses = [new BridgePlayerStatusDto { StatusFlag = 1, StatusTitleFull = "Wanted", StatusReason = "Chelsea" }],
            ContractEndDate = "2031-06-30",
            ContractHasEndDate = true,
            ContractType = new BridgeSortedValueDto { DisplayValue = "Full Contract" },
            ContractStatus = new BridgeSortedValueDto { DisplayValue = "Full-Time" },
            Wage = new BridgeOptionDto { PropertyValue = 81365, DisplayValue = "$110K - $125K p/w" },
            TransferValue = new BridgeTransferValueDto { AskingPrice = 40500000, TransferValueRangeString = "$40M" },
            TransferStatus = new BridgeTransferStatusDto { TransferStatusDescription = new BridgeTransferStatusTextDto { Text = "Not set" } },
            LoanStatus = new BridgeTransferStatusDto { TransferStatusDescription = new BridgeTransferStatusTextDto { Text = "Unavailable" } },
            InterestedClubsCount = 2,
            ActiveTransferOffersCount = 0,
            Appearances = 7,
            Minutes = 630,
            ExpectedGoals = 0.456,
            PassCompletionPercentage = 94,
            ReportDate = "2028-10-12",
            ReportScout = "Bryn Davies",
            ReportAbility = "Decent Premier League player",
            ReportPotential = "Good Premier League player",
            ReportProsCons = new BridgeProsConsDto
            {
                ProsList = [new BridgeProConDto { ProConsLongString = "Consistent performer" }],
                ConsList = [new BridgeProConDto { ProConsLongString = "Only plays one position" }]
            },
            ReportTransfer = new BridgeTransferInfoDto
            {
                ExpectedTransferValue = new BridgeReportLineDto { ShortString = "$35M - $45M" },
                ExpectedWageDemands = new BridgeReportLineDto { ShortString = "$115K - $140K p/w" },
                ExpectedTransferInterest = new BridgeReportLineDto { ShortString = "Very interested" },
                ExpectedLoanInterest = new BridgeReportLineDto { ShortString = "Dubious" }
            },
            AttributeBounds = new Dictionary<string, JsonElement>
            {
                ["AttributeTackling.AttributeMinValue"] = JsonSerializer.SerializeToElement(15),
                ["AttributeTackling.AttributeMaxValue"] = JsonSerializer.SerializeToElement(15)
            }
        };

        var profile = dto.BuildAdapter(_config)
            .AddParameters(MappingConfig.TacticKeysParameter, keys)
            .AddParameters(MappingConfig.StatusKeysParameter, statusKeys)
            .AdaptToType<PlayerProfile>();

        var response = profile.BuildAdapter(_config).AdaptToType<PlayerProfileResponse>();

        Assert.Equal("Aurele Amenda", response.Name);
        Assert.Equal(197, response.HeightCm);
        Assert.Null(response.IsOwnClub);
        Assert.Equal("Right", response.Footedness!.Preferred);
        Assert.Equal(11, response.Footedness.Left);
        Assert.Equal(20, response.Footedness.Right);
        Assert.Equal(2, response.Traits!.Count);
        Assert.Equal("BallPlayingCentreBack", response.BestRole);
        Assert.Equal("CentreBackOutOfPossession", response.BestOutOfPossessionRole);
        Assert.Equal("5/5", response.KnowledgeLevel);
        Assert.Equal("$40M", response.ScoutedValue);
        Assert.Equal("$110K p/w - $125K p/w", response.ScoutedWage);
        Assert.True(response.IsShortlisted);
        Assert.Null(response.IsBeingScouted);
        Assert.Equal(12, response.DaysSinceLastScouted);
        Assert.Equal(0.46, response.SeasonStats!.ExpectedGoals);
        Assert.Equal(40500000L, response.Contract!.AskingPrice);
        Assert.Null(response.Contract.StartDate);
        Assert.Null(response.Contract.Bonuses);
        Assert.Null(response.Contract.Clauses);
        Assert.Equal("15", response.Attributes!["technical"]["Tackling"]);
        Assert.Equal("Bryn Davies", response.Report!.Scout);
        Assert.Single(response.Report.Pros!);
        Assert.Single(response.Report.Cons!);
    }

    [Fact]
    public void Unscouted_player_masks_footedness_traits_attributes_and_report_while_keeping_public_stats()
    {
        var dto = new BridgePlayerProfileDto
        {
            Id = 155428,
            Name = "Ibrahim Al-Hafith",
            Age = 38,
            Height = 187,
            Footedness = new BridgeFootednessDto
            {
                PreferredFoot = 5,
                PreferredFootString = "Unknown",
                LeftFootedness = 0,
                RightFootedness = 0
            },
            Traits = null,
            Appearances = 1,
            Minutes = 90,
            AverageRating = 4.7,
            ReportDate = "1900-01-01",
            DaysSinceLastScouted = new BridgeSortedValueDto { SortValue = 30000 },
            AttributeBounds = new Dictionary<string, JsonElement>
            {
                ["AttributeFinishing.AttributeMinValue"] = JsonSerializer.SerializeToElement(-1),
                ["AttributeFinishing.AttributeMaxValue"] = JsonSerializer.SerializeToElement(-1)
            }
        };

        var profile = dto.BuildAdapter(_config).AdaptToType<PlayerProfile>();
        var response = profile.BuildAdapter(_config).AdaptToType<PlayerProfileResponse>();

        Assert.Null(response.Footedness);
        Assert.Null(response.Traits);
        Assert.Null(response.Report);
        Assert.Null(response.DaysSinceLastScouted);
        Assert.Null(response.Attributes!["technical"]["Finishing"]);
        Assert.Equal(187, response.HeightCm);
        Assert.Equal(4.7, response.AverageRating);
        Assert.Equal(1, response.SeasonStats!.Appearances);
        Assert.Equal(90, response.SeasonStats.Minutes);
    }

    [Fact]
    public void Loaned_player_and_active_injury_map_cleanly_without_exposing_inactive_injury()
    {
        var loaned = new BridgePlayerProfileDto
        {
            Id = 67260207,
            Name = "Unai Vencedor",
            Club = "Levante",
            ContractClub = "Wrexham",
            LoanIsValid = true,
            LoanEndDate = "2029-07-01",
            CurrentInjury = new BridgeInjuryDto { IsActive = false, InjuryDescription = "" }
        };

        var loanedProfile = loaned.BuildAdapter(_config).AdaptToType<PlayerProfile>();
        Assert.Null(loanedProfile.Injury);
        Assert.NotNull(loanedProfile.Loan);
        Assert.Equal("Wrexham", loanedProfile.Loan!.FromClub);
        Assert.Equal("Levante", loanedProfile.Loan.ToClub);
        Assert.Equal("2029-07-01", loanedProfile.Loan.EndDate);

        var injured = new BridgePlayerProfileDto
        {
            Id = 2000290759,
            Name = "Hugo Camberos",
            IsInjured = true,
            CurrentInjuryIsRecurring = true,
            CurrentInjury = new BridgeInjuryDto
            {
                IsActive = true,
                InjuryDescription = "Twisted ankle",
                InjuryReturnDays = 2,
                InjuryDurationLong = "Expected to return in 1 - 3 days"
            }
        };

        var injuredProfile = injured.BuildAdapter(_config).AdaptToType<PlayerProfile>();
        Assert.True(injuredProfile.IsInjured);
        Assert.NotNull(injuredProfile.Injury);
        Assert.Equal("Twisted ankle", injuredProfile.Injury!.Description);
        Assert.Equal(2, injuredProfile.Injury.ReturnDays);
        Assert.True(injuredProfile.Injury.IsRecurring);
    }

    [Fact]
    public void Own_club_squad_contract_enriches_profile_with_clauses_and_promises()
    {
        var profile = new PlayerProfile { Id = 67186869, Name = "Antonio Sivera", IsOwnClub = true };

        var squadContract = new BridgeSquadContractDto
        {
            Id = 67186869,
            StartDate = "2027-07-07",
            EndDate = "2031-06-30",
            HasEndDate = true,
            Wage = new BridgeOptionDto { PropertyValue = 42073, DisplayValue = "$57K p/w" },
            AgreedPlayingTime = new BridgeSortedValueDto { DisplayValue = "Regular Starter" },
            Clauses = [new BridgeContractTermDto { AddOnNameString = "Relegation Wage Drop", AddOnValueString = "25%" }],
            Promises = [new BridgePromiseDto { InteractionPromiseTitle = "Keep clean sheets", InteractionPromiseDaysRemaining = 14 }]
        };

        squadContract.Adapt(profile, _config);
        var response = profile.BuildAdapter(_config).AdaptToType<PlayerProfileResponse>();

        Assert.True(response.IsOwnClub);
        Assert.Equal("2027-07-07", response.Contract!.StartDate);
        Assert.Single(response.Contract.Clauses!);
        Assert.Equal("Regular Starter", response.SquadStatus!.Agreed);
        Assert.Single(response.Promises!);
    }
}
