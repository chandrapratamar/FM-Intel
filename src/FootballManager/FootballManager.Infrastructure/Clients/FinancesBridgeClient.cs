using FootballManager.Application.Interfaces;
using FootballManager.Domain.Finances;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos;
using FootballManager.Infrastructure.Dtos.Finances;
using Mapster;

namespace FootballManager.Infrastructure.Clients;

// The club's finance screens in one read of the user's club, and its transfer clauses screen in one list. The game
// answers a session's first read of them mostly pending, as it builds the screens' data; a second read answers.
internal sealed class FinancesBridgeClient(GameBridge bridge) : IFinancesGameClient
{
    public async Task<ClubFinances> GetFinancesAsync(CancellationToken cancellationToken = default)
    {
        var financesRead = ReadAsync(cancellationToken);
        var clausesRead = ClausesAsync(cancellationToken);
        await Task.WhenAll(financesRead, clausesRead);

        var record = await financesRead;
        var clausePlayers = await clausesRead;

        if (record.Pending is { Count: > 0 })
        {
            record = await ReadAsync(cancellationToken);
        }

        if (clausePlayers.Items.Any(row => row.Pending is { Count: > 0 }))
        {
            clausePlayers = await ClausesAsync(cancellationToken);
        }

        var finances = record.Values.Adapt<ClubFinances>();

        if (record.Values.CanViewClauses != false)
        {
            var clauses = Clauses(clausePlayers.Items.Select(row => row.Values));
            finances.TransferClauses = clauses.Where(clause => clause.PaymentsLeft is null).ToList();

            if (finances.Debts is { } debts)
            {
                debts.Instalments = clauses.Where(clause => clause.PaymentsLeft is not null).ToList();
            }
        }

        return finances;
    }

    // Each clause with the player of its row. The game can hold a clause twice under two ids (a player's 30 % sell-on
    // listed twice, once on his contract screen): the same clause is given once.
    private static List<TransferClause> Clauses(IEnumerable<BridgeClausePlayerDto> players)
    {
        return players
            .SelectMany(player => (player.Clauses ?? []).Select(clause =>
            {
                var read = clause.Adapt<TransferClause>();
                read.PlayerId = player.Id;
                read.Player = player.Name ?? string.Empty;
                return read;
            }))
            .Where(clause => clause.Kind.Length > 0)
            .DistinctBy(clause => (clause.PlayerId, clause.Kind, clause.Value, clause.Details, clause.IsPaidByClub,
                clause.PaymentsLeft, clause.MonthsLeft))
            .ToList();
    }

    private Task<BridgeRecordDto<BridgeFinancesDto>> ReadAsync(CancellationToken cancellationToken)
    {
        return bridge.GetRecordAsync<BridgeFinancesDto>(
            BridgeQuery.FromHuman().Base(FinanceConstants.Club).Props(FinanceConstants.Properties), cancellationToken);
    }

    private Task<BridgeListDto<BridgeClausePlayerDto>> ClausesAsync(CancellationToken cancellationToken)
    {
        return bridge.GetListAsync<BridgeClausePlayerDto>(
            BridgeQuery.FromHuman().List(FinanceConstants.ClausePlayers).Props(FinanceConstants.ClauseProperties),
            cancellationToken);
    }
}
