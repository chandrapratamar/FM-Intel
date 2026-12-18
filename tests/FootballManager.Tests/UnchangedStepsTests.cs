using FootballManager.Application.Interfaces;
using FootballManager.Application.Services;
using FootballManager.Domain.Tactics.Editing;
using NSubstitute;

namespace FootballManager.Tests;

// A setting asked for that the tactic already holds is reported, not dropped: the answer accounts for every one.
public class UnchangedStepsTests
{
    // The lineup slot of a playmaker, whose role sets PassingRisk to TakeMoreRisks.
    private const int Playmaker = 5;
    private const string PlayerInstructionNone = TacticEditingService.NoInstruction;

    private readonly ITacticEditorGameClient _game = Substitute.For<ITacticEditorGameClient>();
    private readonly TacticEditingService _editing;

    public UnchangedStepsTests()
    {
        _game.GetOptionsAsync(Arg.Any<CancellationToken>()).Returns(Options());
        _game.GetTacticAsync(Arg.Any<CancellationToken>()).Returns(_ => Tactic());
        _game.GetPlayerInstructionsAsync(Arg.Any<int>(), Arg.Any<bool>(), Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, PlayerInstructionSetting> { ["PassingRisk"] = new(PlayerInstructionNone, false) });
        _game.GetPlayerInstructionsAsync(Playmaker, true, Arg.Any<CancellationToken>())
            .Returns(new Dictionary<string, PlayerInstructionSetting> { ["PassingRisk"] = new("TakeMoreRisks", true) });
        _game.SetTeamInstructionAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(call => new WriteOutcome(null, call.ArgAt<string>(1)));
        _editing = new TacticEditingService(_game);
    }

    [Fact]
    public async Task A_team_instruction_already_held_is_reported_unchanged_and_not_written()
    {
        var changes = new TacticChanges
        {
            Slot = 1,
            TeamInstructions = { ["AttackingTransition"] = "AttackTransitionCounter", ["Tempo"] = "LowerTempo" }
        };

        var edit = (await _editing.SetTacticAsync(changes, apply: true)).Value;

        var transition = Assert.Single(edit.Steps, step => step.Subject == "AttackingTransition");
        Assert.Equal(EditStepStatus.Unchanged, transition.Status);
        Assert.Contains(edit.Steps, step => step.Subject == "Tempo" && step.Status == EditStepStatus.Done);
        await _game.DidNotReceive().SetTeamInstructionAsync("AttackingTransition", Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task A_mentality_already_held_is_reported_unchanged_in_a_dry_run()
    {
        var edit = (await _editing.SetTacticAsync(new TacticChanges { Slot = 1, Mentality = "Balanced" }, apply: false)).Value;

        var step = Assert.Single(edit.Steps);
        Assert.Equal(("Mentality", EditStepStatus.Unchanged), (step.Action, step.Status));
    }

    [Fact]
    public async Task An_instruction_the_role_already_sets_is_reported_unchanged_with_the_reason()
    {
        var changes = new TacticChanges
        {
            Slot = 1,
            Lineup = [new LineupChange { PlayerId = Playmaker + 1, Instructions = new ByPhase<List<string>> { InPossession = ["TakeMoreRisks"] } }]
        };

        var edit = (await _editing.SetTacticAsync(changes, apply: true)).Value;

        var step = Assert.Single(edit.Steps);
        Assert.Equal(("Player instruction", EditStepStatus.Unchanged), (step.Action, step.Status));
        Assert.Contains("role or position", step.Detail);
        await _game.DidNotReceiveWithAnyArgs().SetPlayerInstructionAsync(default, default, default!, default!);
    }

    [Fact]
    public async Task Groups_the_list_leaves_out_are_not_reported()
    {
        var changes = new TacticChanges
        {
            Slot = 1,
            Lineup = [new LineupChange { PlayerId = 3, Instructions = new ByPhase<List<string>> { InPossession = [] } }]
        };

        var edit = (await _editing.SetTacticAsync(changes, apply: true)).Value;

        Assert.Empty(edit.Steps);
    }

    private static TacticOptions Options()
    {
        return new TacticOptions
        {
            ActiveSlot = 1,
            Mentalities = [new TacticOption("Defensive", null), new TacticOption("Balanced", null)],
            TeamInstructions =
            [
                new TeamInstructionOptions
                {
                    Key = "AttackingTransition",
                    Options = [new TacticOption("AttackTransitionHoldShape", null), new TacticOption("AttackTransitionCounter", null)]
                },
                new TeamInstructionOptions
                {
                    Key = "Tempo",
                    Options = [new TacticOption("HigherTempo", null), new TacticOption("LowerTempo", null)]
                }
            ],
            PlayerInstructions =
            [
                new PlayerInstructionGroup
                {
                    Key = "PassingRisk",
                    InPossession = true,
                    Options = [new TacticOption("TakeMoreRisks", null), new TacticOption("TakeFewerRisks", null), new TacticOption(PlayerInstructionNone, null)]
                }
            ]
        };
    }

    // Players 1-11 start in slots 0-10; the tactic plays Balanced, counter-attacks and a higher tempo.
    private static EditableTactic Tactic()
    {
        return new EditableTactic
        {
            ActiveSlot = 1,
            Slots = [1, 2, 3],
            Mentality = "Balanced",
            TeamInstructions = { ["AttackingTransition"] = "AttackTransitionCounter", ["Tempo"] = "HigherTempo" },
            Lineup = Enumerable.Range(0, 11).Select(index => new EditableSlot { Index = index, PlayerId = index + 1, PlayerName = $"Player {index + 1}" }).ToList(),
            Squad = Enumerable.Range(1, 11).ToDictionary(id => id, id => $"Player {id}")
        };
    }
}
