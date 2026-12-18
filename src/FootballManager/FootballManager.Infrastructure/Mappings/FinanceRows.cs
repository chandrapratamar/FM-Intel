using FootballManager.Domain.Finances;
using FootballManager.Infrastructure.Dtos.Finances;

namespace FootballManager.Infrastructure.Mappings;

// The finance screens' lists as the domain keeps them. The game ends some lists with a row of them all, named in its
// display language ("Général"), so it's told apart by what it holds, not by its name.
internal static class FinanceRows
{
    /// <summary>The breakdown's lines with money in them, largest first.</summary>
    public static List<BridgeFinanceLineDto> WithMoney(List<BridgeFinanceLineDto>? lines)
    {
        return (lines ?? [])
            .Where(line => line.PropertyValue is not null and not 0 && !string.IsNullOrWhiteSpace(line.Name))
            .OrderByDescending(line => line.PropertyValue)
            .ToList();
    }

    /// <summary>The loans; the summary row of them all is the one without dates.</summary>
    public static List<BridgeLoanDto> Loans(List<BridgeLoanDto>? rows)
    {
        return (rows ?? []).Where(row => row.HasStartDate == true && !string.IsNullOrWhiteSpace(row.Title)).ToList();
    }

    /// <summary>
    /// The squad statuses some player has. The row of them all comes last, its players and wages adding up the
    /// others' (only the last is checked: with every player on one status, that status's row adds up the rest too).
    /// </summary>
    public static List<BridgeSquadStatusWagesDto> SquadStatuses(List<BridgeSquadStatusWagesDto>? rows)
    {
        var all = rows ?? [];
        var total = all.Count > 1 && IsTotal(all[^1], all) ? all[^1] : null;

        return all
            .Where(row => row.Quantity > 0 && !string.IsNullOrWhiteSpace(row.Name) && !ReferenceEquals(row, total))
            .ToList();
    }

    /// <summary>The end of this season and the next two, as the balance projection names them.</summary>
    public static List<FinanceProjection> Projections(BridgeFinancesDto finances)
    {
        return Enumerable.Range(0, 3)
            .Select(season => (Season: Point(finances.BalanceProjection, season)?.ThisSeason, Index: season))
            .Where(season => !string.IsNullOrWhiteSpace(season.Season))
            .Select(season => new FinanceProjection
            {
                Season = season.Season!,
                Balance = Point(finances.BalanceProjection, season.Index)?.PropertyValue,
                ProfitLoss = Point(finances.ProfitLossProjection, season.Index)?.PropertyValue,
                Turnover = Point(finances.TurnoverProjection, season.Index)?.PropertyValue,
                TransferBudget = Point(finances.TransferBudgetProjection, season.Index)?.PropertyValue
            })
            .ToList();
    }

    private static bool IsTotal(BridgeSquadStatusWagesDto row, List<BridgeSquadStatusWagesDto> all)
    {
        var others = all.Where(other => !ReferenceEquals(other, row)).ToList();

        return others.Count > 0
               && row.Quantity == others.Sum(other => other.Quantity ?? 0)
               && row.TotalBasicWageValue == others.Sum(other => other.TotalBasicWageValue ?? 0);
    }

    private static BridgeProjectionPointDto? Point(BridgeProjectionDto? projection, int season)
    {
        return season switch
        {
            0 => projection?.ProjectionEndOfSeasonOne,
            1 => projection?.ProjectionEndOfSeasonTwo,
            _ => projection?.ProjectionEndOfSeasonThree
        };
    }
}
