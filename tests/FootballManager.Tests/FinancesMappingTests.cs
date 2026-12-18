using FootballManager.Api.Responses.Finances;
using FootballManager.Domain.Finances;
using FootballManager.Infrastructure.Dtos.Finances;
using Mapster;

namespace FootballManager.Tests;

// The club's finance screens as a French game sent them for Caernarfon Town: amounts in pounds, wages per week, the
// game's own texts in euros.
public class FinancesMappingTests
{
    private readonly TypeAdapterConfig _config = new();

    public FinancesMappingTests()
    {
        new Infrastructure.Mappings.MappingConfig().Register(_config);
        new Api.Mappings.MappingConfig().Register(_config);
    }

    [Fact]
    public void Amounts_stay_in_pounds_with_the_games_text_and_only_lines_with_money_are_kept_largest_first()
    {
        var finances = Read(Caernarfon());

        Assert.Equal((-173156L, 1759L), (finances.Balance!.Value, finances.TransferBudget!.Value));
        Assert.Equal((3716L, 4077L, -361L), (finances.Wages!.WeeklyBudget!.Value, finances.Wages.WeeklySpending!.Value, finances.Wages.WeeklyRemaining!.Value));
        Assert.Equal("18 744 € p/m", finances.Wages.Budget);
        Assert.Equal(["Collecte de fonds", "Abonnements"], finances.ThisSeason!.IncomeLines.Select(line => line.Name));
        Assert.Equal("29,04K €", finances.ThisSeason.IncomeLines[0].Display);
        Assert.Equal(2616, finances.ThisSeason.ProfitLoss);
    }

    [Fact]
    public void The_debts_screens_summary_row_without_dates_is_no_loan()
    {
        var loan = Assert.Single(Read(Caernarfon()).Debts!.Loans);

        Assert.Equal(("Emprunt bancaire", "11,94K €", "417 €"), (loan.Title, loan.Remaining, loan.MonthlyRepayment));
        Assert.Equal(("2028-01-12", "2033-01-10"), (loan.StartDate, loan.EndDate));
    }

    [Fact]
    public void The_wages_screens_row_of_every_status_and_statuses_without_players_are_left_out()
    {
        var statuses = Read(Caernarfon()).Wages!.BySquadStatus;

        Assert.Equal(["Joueur Vedette", "Joueur important"], statuses.Select(status => status.SquadStatus));
        Assert.Equal("950 €", statuses[0].AdvisedMaximum);
    }

    [Fact]
    public void A_squad_with_every_player_on_one_status_keeps_that_status()
    {
        var finances = Caernarfon();
        finances.WagesScreen!.PlayerTypeWageData = [Status("Jeune joueur", 22, 100, "250 €"), Status("Général", 22, 100, "0 €")];

        Assert.Equal(["Jeune joueur"], Read(finances).Wages!.BySquadStatus.Select(status => status.SquadStatus));
    }

    [Fact]
    public void The_projections_are_named_by_season()
    {
        var projections = Read(Caernarfon()).Projections;

        Assert.Equal(["2030/31", "2031/32"], projections.Select(projection => projection.Season));
        Assert.Equal((-367514L, -181259L), (projections[0].Balance!.Value, projections[0].ProfitLoss!.Value));
    }

    [Fact]
    public void A_screen_the_manager_cant_see_is_left_out_and_an_unanswered_flag_hides_nothing()
    {
        var finances = Caernarfon();
        finances.CanViewWages = false;
        finances.CanViewDebts = false;
        finances.CanViewIncome = false;
        finances.CanViewReport = null;

        var read = Read(finances);

        Assert.Null(read.Wages);
        Assert.Null(read.Debts);
        Assert.Empty(read.ThisSeason!.IncomeLines);
        Assert.NotEmpty(read.ThisSeason.ExpenditureLines);
        Assert.Equal(-173156, read.Balance);
    }

    [Fact]
    public void The_answer_names_its_currency_and_leaves_out_empty_lists()
    {
        var finances = Caernarfon();
        finances.Loans = [];

        var response = Read(finances).Adapt<ClubFinancesResponse>(_config);

        Assert.Equal("GBP", response.Currency);
        Assert.Null(response.Debts!.Loans);
        Assert.Null(response.LastSeason!.IncomeLines);
        Assert.Null(response.Wages!.BySquadStatus![0].IsOverWages);
    }

    private ClubFinances Read(BridgeFinancesDto finances)
    {
        return finances.Adapt<ClubFinances>(_config);
    }

    private static BridgeFinancesDto Caernarfon()
    {
        return new BridgeFinancesDto
        {
            Name = "Caernarfon Town",
            CanViewReport = true,
            CanViewIncome = true,
            CanViewExpenditure = true,
            CanViewWages = true,
            CanViewDebts = true,
            CanViewProjections = true,
            CanViewBudgets = true,
            Balance = -173156,
            TransferBudget = 1759,
            TransferSpending = 10483,
            WageBudget = 3716,
            WageSpending = 4077.4,
            WageCommitted = 4077,
            WageRemaining = -361,
            WagesScreen = new BridgeWagesScreenDto
            {
                CurrentWageBudgetValueWithText = "18 744 € p/m",
                CurrentWageTotalValueWithText = "20 566 € par mois",
                WageBudgetPercentage = 109.71,
                PlayerTypeWageData =
                [
                    Status("Joueur Vedette", 1, 256, "950 €"),
                    Status("Joueur important", 5, 1163, "825 €"),
                    Status("Super-sub", 0, 0, "330 €"),
                    Status("Général", 6, 1419, "0 €")
                ]
            },
            IncomeThisSeason = 63528,
            ExpenditureThisSeason = 60912,
            IncomeLines =
            [
                Line("Abonnements", 13056, "15,19K €"),
                Line("Joueurs vendus", 0, "0 €"),
                Line("Collecte de fonds", 24946, "29,04K €")
            ],
            ExpenditureLines = [Line("Salaires joueurs", 21434, "24,95K €")],
            IncomeLastSeason = 338748,
            ExpenditureLastSeason = 387171,
            TotalDebt = 183896,
            NetDebt = 183896,
            TransferDebt = 0,
            Loans =
            [
                Loan("Emprunt bancaire", "2028-01-12", "2033-01-10", dated: true),
                Loan("Général", "1900-01-01", "1900-01-01", dated: false)
            ],
            BalanceProjection = Projection(-367514, -557836),
            ProfitLossProjection = Projection(-181259, -190322)
        };
    }

    private static BridgeSquadStatusWagesDto Status(string name, int players, long weekly, string advised)
    {
        return new BridgeSquadStatusWagesDto { Name = name, Quantity = players, TotalBasicWageValue = weekly, AdvisedMaxBasicWage = advised };
    }

    private static BridgeFinanceLineDto Line(string name, long pounds, string text)
    {
        return new BridgeFinanceLineDto { Name = name, PropertyValue = pounds, DisplayValue = text };
    }

    private static BridgeLoanDto Loan(string title, string start, string end, bool dated)
    {
        return new BridgeLoanDto
        {
            Title = title,
            PropertyValue = 20542,
            OriginalDebt = "23,91K €",
            RemainingDebt = "11,94K €",
            PayablePerMonth = "417 €",
            StartDate = start,
            EndDate = end,
            HasStartDate = dated,
            HasEndDate = dated
        };
    }

    // Two seasons are enough to show the order; the game gives three.
    private static BridgeProjectionDto Projection(long thisSeason, long nextSeason)
    {
        return new BridgeProjectionDto
        {
            ProjectionEndOfSeasonOne = new BridgeProjectionPointDto { PropertyValue = thisSeason, ThisSeason = "2030/31" },
            ProjectionEndOfSeasonTwo = new BridgeProjectionPointDto { PropertyValue = nextSeason, ThisSeason = "2031/32" }
        };
    }
}
