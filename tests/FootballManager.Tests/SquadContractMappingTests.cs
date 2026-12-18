using FootballManager.Api.Responses.Players;
using FootballManager.Domain.Players;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Players;
using FootballManager.Infrastructure.Dtos.Scouting;
using Mapster;

namespace FootballManager.Tests;

// A squad player's contract in full, laid onto the player read on his own, as the game's contract screen shows it.
public class SquadContractMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public SquadContractMappingTests()
    {
        new Infrastructure.Mappings.MappingConfig().Register(_config);
        new Api.Mappings.MappingConfig().Register(_config);
    }

    [Fact]
    public void The_contract_comes_with_its_start_bonuses_clauses_and_the_players_squad_status()
    {
        var player = Read(new BridgeSquadContractDto
        {
            Id = 7,
            StartDate = "2029-12-30",
            EndDate = "2031-06-30",
            HasEndDate = true,
            Status = Sorted("Contrat à mi-temps"),
            Wage = new BridgeOptionDto { DisplayValue = "1,4K € p/m", PropertyValue = 323 },
            Bonuses = [Term("Prime de but", "160 €")],
            Clauses =
            [
                Term("Montant de la clause libératoire", "156M €"),
                Term("Prime de buts inscrits (saison)", "2,5K €", "2 500 € après 5 buts en championnat sur la saison")
            ],
            AgreedPlayingTime = Sorted("Joueur important", 23),
            FutureAgreedPlayingTime = Sorted("-", 0),
            ActualPlayingTime = Sorted("Indésirable dans l'équipe", 3),
            ComparedWithAgreed = "Inférieur au temps de jeu promis"
        });

        var contract = player.Contract!;
        Assert.Equal(("2029-12-30", "2031-06-30", "1,4K € p/m"), (contract.StartDate, contract.EndDate, contract.Wage));
        Assert.Equal("160 €", Assert.Single(contract.Bonuses).Value);
        Assert.Equal(["Montant de la clause libératoire", "Prime de buts inscrits (saison)"], contract.Clauses.Select(clause => clause.Name));
        Assert.Equal("2 500 € après 5 buts en championnat sur la saison", contract.Clauses[1].Details);
        Assert.Null(contract.Clauses[0].Details);
        Assert.Equal("Joueur important", player.SquadStatus!.Agreed);
        Assert.Null(player.SquadStatus.Future);
        Assert.Equal("Inférieur au temps de jeu promis", player.SquadStatus.ComparedWithAgreed);
        Assert.Equal("Dylan", player.Name);
    }

    [Fact]
    public void A_loan_comes_with_its_clubs_fees_terms_and_options()
    {
        var player = Read(new BridgeSquadContractDto
        {
            Id = 7,
            LoanIsValid = true,
            ContractClub = "Girona",
            LoanClub = "Eibar",
            LoanStartDate = "2030-07-13",
            LoanEndDate = "2031-06-30",
            LoanWageContribution = "37,5K € p/m pour la durée du prêt",
            LoanMonthlyFee = Sorted("24K €", 20702),
            LoanUnusedMonthlyFee = Sorted("-", 0),
            LoanTerms = [Term("Le prêt ne peut pas être résilié", "")],
            LoanOptions = [Term("Option d'achat", "825K €")]
        });

        var loan = player.Loan!;
        Assert.Equal(("Girona", "Eibar"), (loan.FromClub, loan.ToClub));
        Assert.Equal(("2030-07-13", "2031-06-30"), (loan.StartDate, loan.EndDate));
        Assert.Equal("24K €", loan.MonthlyFee);
        Assert.Null(loan.UnusedMonthlyFee);
        Assert.Null(Assert.Single(loan.Terms).Value);
        Assert.Equal("825K €", Assert.Single(loan.Options).Value);
    }

    [Fact]
    public void A_player_not_on_loan_has_none()
    {
        var player = Read(new BridgeSquadContractDto { Id = 7, LoanIsValid = false, ContractClub = "Caernarfon" });

        Assert.Null(player.Loan);
        Assert.Empty(player.Contract!.Clauses);
    }

    [Theory]
    [InlineData(20, 30, 20, true)]
    [InlineData(20, 30, 30, false)]
    [InlineData(20, 30, 40, null)]
    [InlineData(20, null, 20, null)]
    [InlineData(20, 20, 20, null)]
    [InlineData(20, 30, null, null)]
    public void Loan_direction_uses_the_managed_club_id(int? from, int? to, int? club, bool? outgoing)
    {
        var contract = new BridgeSquadContractDto
        {
            Id = 7,
            LoanIsValid = true,
            ContractClub = "Sporting",
            LoanClub = "Sporting",
            ContractClubId = from,
            LoanClubId = to
        };
        var player = new Player { Id = 7, Name = "Dylan" };
        contract.BuildAdapter(_config)
            .AddParameters(Infrastructure.Mappings.MappingConfig.SquadClubIdParameter, club.GetValueOrDefault())
            .AdaptTo(player);

        Assert.Equal(outgoing, player.Adapt<PlayerResponse>(_config).Loan!.IsOutgoing);
    }

    [Fact]
    public void A_promise_reads_with_its_deadline_and_how_the_player_sees_it()
    {
        var player = Read(new BridgeSquadContractDto
        {
            Id = 7,
            Promises =
            [
                new BridgePromiseDto
                {
                    StartDate = "2030-07-01",
                    EndDate = "2030-12-28",
                    InteractionPromiseTitle = "L'utilisera à son poste de prédilection comme arrière gauche",
                    InteractionPromiseDaysRemaining = 168,
                    InteractionPromiseStatusText = "Content de bientôt pouvoir évoluer à son poste"
                }
            ]
        });

        var promise = Assert.Single(player.Promises);
        Assert.Equal(("2030-12-28", 168), (promise.EndDate, promise.DaysRemaining));
        Assert.Equal("Content de bientôt pouvoir évoluer à son poste", promise.Progress);
    }

    [Fact]
    public void The_answer_marks_a_greyed_out_clause_and_leaves_out_what_is_empty()
    {
        var player = Read(new BridgeSquadContractDto
        {
            Id = 7,
            Clauses = [Term("Augmentation annuelle du salaire", "5 %"), Term("Clause de relégation", "1M €", disabled: true)]
        });

        var response = player.Adapt<PlayerResponse>(_config);

        Assert.Equal([null, true], response.Contract!.Clauses!.Select(clause => clause.Inactive));
        Assert.Null(response.Contract.Bonuses);
        Assert.Null(response.Promises);
        Assert.Null(response.Loan);
    }

    // As the squad's contract read is laid onto the player read on his own.
    private Player Read(BridgeSquadContractDto contract)
    {
        var player = new Player { Id = 7, Name = "Dylan" };
        contract.Adapt(player, _config);
        return player;
    }

    private static BridgeContractTermDto Term(string name, string value, string details = "", bool disabled = false)
    {
        return new BridgeContractTermDto
        {
            AddOnNameString = name,
            AddOnValueString = value,
            AddOnAdditionalInfoString = details,
            IsDisabled = disabled
        };
    }

    private static BridgeSortedValueDto Sorted(string text, double sort = 1)
    {
        return new BridgeSortedValueDto { DisplayValue = text, SortValue = sort };
    }
}
