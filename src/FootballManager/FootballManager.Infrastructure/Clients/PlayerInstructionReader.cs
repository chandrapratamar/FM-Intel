using System.Globalization;
using FootballManager.Application.Exceptions;
using FootballManager.Infrastructure.Constants;
using FootballManager.Infrastructure.Dtos.Tactics.Editing;
using FootballManager.Infrastructure.Mappings;

namespace FootballManager.Infrastructure.Clients;

// A lineup slot's player instructions in one phase of the active tactic: the option each of the phase's groups holds,
// as the catalog's option id, and whether the slot's role or position locks it. Instructions belong to the slot, not
// the player: they stay when players change.
internal sealed class PlayerInstructionReader(GameBridge bridge, GameVocabulary vocabulary)
{
    /// <summary>The option of a group that leaves it unset, as tactic edits take it.</summary>
    public const string NoInstruction = "None";

    private const int Attempts = 4;
    private static readonly TimeSpan RetryDelay = TimeSpan.FromMilliseconds(250);

    /// <exception cref="GameUnavailableException">The game didn't answer every group, even when asked again.</exception>
    public async Task<List<(BridgePlayerInstructionGroupDto Group, ulong Option, bool Locked)>> ReadAsync(
        int index, bool inPossession, CancellationToken cancellationToken)
    {
        var groups = (await vocabulary.PlayerInstructionsAsync(cancellationToken))
            .Where(group => group.Group is not null && group.GroupId is not null && InPhase(group, inPossession))
            .ToList();

        // Busy with other reads (a tactic's role tables, the other slots' instructions), the game can answer before it
        // has bound the groups: their rows come back pending, which isn't "no instruction". Those are read again.
        for (var attempt = 1; ; attempt++)
        {
            var answer = await bridge.GetListAsync<BridgeInstructionValueDto>(
                BridgeQuery.OnActiveTactic()
                    .Context(TacticConstants.TeamSelectionIndex, index)
                    .Context(TacticConstants.InPossession, inPossession)
                    .Each(TacticConstants.PlayerInstructionGroupId, 0, TacticConstants.PlayerInstructionGroupCount - 1)
                    .Props([TacticConstants.SelectedPlayerInstruction, TacticConstants.PlayerInstructionLocked]),
                cancellationToken,
                gapsExpected: true);

            // The rows come in group id order.
            var rows = groups.Select(group => (Group: group, Row: answer.Items.ElementAtOrDefault(group.GroupId!.Value))).ToList();

            if (rows.All(row => row.Row is { Pending: null or [], Values.PlayerInstruction: not null }))
            {
                return rows
                    .Select(row => (row.Group, row.Row!.Values.PlayerInstruction!.Value, row.Row.Values.PlayerInstructionLocked == true))
                    .ToList();
            }

            if (attempt == Attempts)
            {
                throw new GameUnavailableException(
                    $"The game didn't answer the player instructions of lineup slot {index} {(inPossession ? "in" : "out of")} possession.");
            }

            await Task.Delay(RetryDelay, cancellationToken);
        }
    }

    /// <summary>
    /// The key of the group's option with <paramref name="id"/>: None for 0, and the id itself for one the catalog
    /// doesn't list.
    /// </summary>
    public static string? OptionKey(BridgePlayerInstructionGroupDto group, ulong? id)
    {
        if (id is null)
        {
            return null;
        }

        var option = group.Options.FirstOrDefault(o => o.Id == id)?.Option;
        return id == 0 ? NoInstruction : option is null ? id.Value.ToString(CultureInfo.InvariantCulture) : TacticKeys.PlayerInstructionKey(option);
    }

    private static bool InPhase(BridgePlayerInstructionGroupDto group, bool inPossession)
    {
        return TacticConstants.OutOfPossessionInstructionGroups.Contains(group.Group) != inPossession;
    }
}
