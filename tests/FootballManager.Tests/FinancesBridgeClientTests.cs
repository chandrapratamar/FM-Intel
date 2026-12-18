using FootballManager.Infrastructure.Clients;
using Mapster;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace FootballManager.Tests;

// The finance screens and the transfer clauses screen, as the plugin answers them: the game leaves a session's first
// read mostly pending, so the client reads again.
public class FinancesBridgeClientTests
{
    private const string Pending = """{ "values": { "TransferBudget": 1759 }, "pending": ["Name", "OverallBalance"] }""";
    private const string Answered = """{ "values": { "Name": "Chelsea", "OverallBalance": 81000000, "TotalDebt": 0 } }""";
    private const string NoClauses = """{ "count": 0, "items": [] }""";

    // As Chelsea's screen lists them: an instalment it pays, one paid to it, and a sell-on clause it holds.
    private const string Clauses = """
        { "count": 2, "items": [
          { "values": { "Person.UniqueId": 1, "Person.Name": "Maximilian Beier", "TransferPersonClauses": [
            { "ClauseDescriptionTitle": "Versements", "ClauseValueString": "8,87M € (tous les 6 mois)",
              "ClauseNumberPaymentsLeft": 2, "ClauseNumberMonthsLeft": 12, "HumanIsBuying": true,
              "ClauseDescriptionString": "Versements deux fois par an jusqu'en juillet 2031.\n\nProchain versement : janvier 2031" } ] } },
          { "values": { "Person.UniqueId": 2, "Person.Name": "Ethan Ampadu", "TransferPersonClauses": [
            { "ClauseDescriptionTitle": "Versements", "ClauseValueString": "58,5K € (tous les 12 mois)",
              "ClauseNumberPaymentsLeft": 1, "ClauseNumberMonthsLeft": 12, "HumanIsBuying": false },
            { "ClauseDescriptionTitle": "Clause de revente", "ClauseValueString": "15 %",
              "ClauseNumberPaymentsLeft": 0, "ClauseNumberMonthsLeft": 0, "HumanIsBuying": false } ] } } ] }
        """;

    static FinancesBridgeClientTests()
    {
        // The client maps through the global settings, as the API registers them.
        new Infrastructure.Mappings.MappingConfig().Register(TypeAdapterConfig.GlobalSettings);
    }

    [Fact]
    public async Task A_first_read_left_pending_is_read_again()
    {
        var game = new QueuedHandler([Pending, Answered], [NoClauses]);

        var finances = await Client(game).GetFinancesAsync();

        Assert.Equal((2, 1), (game.RecordReads, game.ListReads));
        Assert.Equal(("Chelsea", 81000000L), (finances.ClubName, finances.Balance!.Value));
    }

    [Fact]
    public async Task A_first_read_fully_answered_is_enough()
    {
        var game = new QueuedHandler([Answered], [NoClauses]);

        await Client(game).GetFinancesAsync();

        Assert.Equal((1, 1), (game.RecordReads, game.ListReads));
    }

    [Fact]
    public async Task Fractional_breakdown_percentages_preserve_the_finances_and_their_precision()
    {
        const string record = """
            { "values": { "Name": "Tottenham", "TransferBudget": 27000000, "WageBudget": 2300000,
              "IncomeBreakdownThisSeason": [
                { "Name": "Recettes de billetterie", "DisplayValue": "3,52 M €", "PropertyValue": 2617205,
                  "Percentage": 0.18607592582702637, "MonthToMonthPercentage": 0 } ],
              "ExpenditureBreakdownThisSeason": [
                { "Name": "Salaires", "DisplayValue": "16,56 M €", "PropertyValue": 12294536,
                  "Percentage": 2.346442222595215 } ] } }
            """;

        var finances = await Client(new QueuedHandler([record], [NoClauses])).GetFinancesAsync();

        Assert.Equal(27000000L, finances.TransferBudget);
        Assert.Equal(0.18607592582702637, Assert.Single(finances.ThisSeason!.IncomeLines).Percentage);
        Assert.Equal(2.346442222595215, Assert.Single(finances.ThisSeason.ExpenditureLines).Percentage);
    }

    [Fact]
    public async Task Instalments_go_with_the_debts_and_the_other_clauses_apart()
    {
        var finances = await Client(new QueuedHandler([Answered], [Clauses])).GetFinancesAsync();

        var instalments = finances.Debts!.Instalments;
        Assert.Equal(["Maximilian Beier", "Ethan Ampadu"], instalments.Select(clause => clause.Player));
        Assert.Equal((2, true), (instalments[0].PaymentsLeft!.Value, instalments[0].IsPaidByClub));
        Assert.False(instalments[1].IsPaidByClub);
        Assert.Equal("Versements deux fois par an jusqu'en juillet 2031. Prochain versement : janvier 2031", instalments[0].Details);

        var sellOn = Assert.Single(finances.TransferClauses);
        Assert.Equal(("Clause de revente", "15 %", 2), (sellOn.Kind, sellOn.Value, sellOn.PlayerId!.Value));
        Assert.Null(sellOn.PaymentsLeft);
    }

    // As Caernarfon's screen sent Pennie's sell-on: twice, under ids 0 and 1, where his contract shows it once.
    [Fact]
    public async Task A_clause_the_game_holds_twice_is_given_once()
    {
        const string twice = """
            { "count": 1, "items": [ { "values": { "Person.UniqueId": 2000557873, "Person.Name": "Andrew Pennie", "TransferPersonClauses": [
              { "ID": 0, "ClauseDescriptionTitle": "Clause de revente", "ClauseValueString": "30 %", "HumanIsBuying": true,
                "ClauseDescriptionString": "30 % du montant de son prochain transfert seront versés à Andrew Pennie" },
              { "ID": 1, "ClauseDescriptionTitle": "Clause de revente", "ClauseValueString": "30 %", "HumanIsBuying": true,
                "ClauseDescriptionString": "30 % du montant de son prochain transfert seront versés à Andrew Pennie" } ] } } ] }
            """;

        var finances = await Client(new QueuedHandler([Answered], [twice])).GetFinancesAsync();

        Assert.Equal("30 %", Assert.Single(finances.TransferClauses).Value);
    }

    [Fact]
    public async Task Clauses_the_manager_cant_see_are_left_out()
    {
        const string hidden = """{ "values": { "Name": "Chelsea", "TotalDebt": 0, "CanViewTransferClauses": false } }""";

        var finances = await Client(new QueuedHandler([hidden], [Clauses])).GetFinancesAsync();

        Assert.Empty(finances.TransferClauses);
        Assert.Empty(finances.Debts!.Instalments);
    }

    private static FinancesBridgeClient Client(HttpMessageHandler game)
    {
        var factory = Substitute.For<IHttpClientFactory>();
        factory.CreateClient(GameBridge.HttpClientName).Returns(_ => new HttpClient(game) { BaseAddress = new Uri("http://localhost:5121") });
        return new FinancesBridgeClient(new GameBridge(factory, NullLogger<GameBridge>.Instance));
    }
}
