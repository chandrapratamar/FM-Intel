using System.ComponentModel;
using ModelContextProtocol.Server;

namespace McpServer.Tools;

[McpServerToolType]
public static class FinancesTools
{
    [McpServerTool(Name = "get_finances")]
    [Description("Get the user's club's finances from their running Football Manager 27 save, as its finance screens " +
                 "show them, read live from the game: the bank balance (below zero when overdrawn); what's left of " +
                 "the transfer budget and this season's transfer spending; the wages against the board's budget " +
                 "(budget, spending, committed, what's left, the share used, next season's budget once announced) " +
                 "and the wages per squad status with the most the game advises paying a player of that status, " +
                 "which bounds a renewal or a signing; this season's income and expenditure, each line with its " +
                 "amount and share (season tickets, sponsorship, player wages, ...), and last season's totals; the " +
                 "debts (total, net, transfer fees owed net of those owed to the club: below zero when it's owed " +
                 "more), each loan with what's left, the monthly repayment, interest and end date, and each transfer " +
                 "fee paid in instalments, by the club or to it (isPaidByClub), with the amount per payment, payments " +
                 "left and the game's line on the next one; the other clauses of the club's transfers, due by it or " +
                 "to it (sell-on percentages, fees after so many appearances, bonuses, buy-backs); and the game's " +
                 "projections of the balance, profit or loss, turnover and " +
                 "transfer budget at the end of this season and the next two. Amounts are in pounds (currency " +
                 "'GBP'), the unit the game keeps money in whatever currency its screens show, and wages are per " +
                 "week; next to them come the game's own texts in the screens' currency (e.g. '18 744 € p/m'), which " +
                 "are what to quote to the user. A section the game doesn't let the manager see is left out. This " +
                 "only reads. Fails with a 503 when the game isn't running or no save is loaded.")]
    public static async Task<string> GetFinances(IHttpClientFactory httpFactory)
    {
        var http = httpFactory.CreateClient("FootballManagerApi");

        var response = await http.GetAsync("/api/v1/finances");
        return await response.ReadContentOrError();
    }
}
