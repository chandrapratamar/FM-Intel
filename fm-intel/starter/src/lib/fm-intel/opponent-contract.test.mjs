import assert from "node:assert/strict";
import test from "node:test";
import { createParser } from "@openuidev/lang-core";
import { leadAdjustmentKey, opponentContract, opponentRecommendation, reviewedOpponentChanges, selectOpponentAdjustments } from "./opponent-contract.ts";

test("opponent OpenUI keeps evidence classifications and proposed trade-offs", () => {
  const program = 'root = OpponentRecommendation("Protect depth", [{"claim":"Four through-ball assists","basis":"Observed"}], [], [{"claim":"Expected two forwards","basis":"Predicted"}], [{"key":"DefensiveLineBehaviour","value":"DropOff","reason":"Protect space behind","tradeOff":"Concede room in front"}])';
  const parsed = createParser(opponentContract.toJSONSchema()).parse(program);
  assert.deepEqual(parsed.meta.errors, []);
  const draft = opponentRecommendation.parse(parsed.root.props);
  assert.equal(draft.strengths[0].basis, "Observed");
  assert.equal(draft.threats[0].basis, "Predicted");
  assert.equal(draft.adjustments[0].tradeOff, "Concede room in front");
});

test("only checked settings from this opponent draft can enter review", () => {
  const draft = [{ key: "DefensiveLineBehaviour", value: "DropOff" }, { key: "Tempo", value: "HigherTempo" }];
  assert.deepEqual(selectOpponentAdjustments(draft, ["DefensiveLineBehaviour"]), { DefensiveLineBehaviour: "DropOff" });
  assert.throws(() => selectOpponentAdjustments(draft, ["PassingDirectness"]), /outside this opponent draft/);
  assert.throws(() => selectOpponentAdjustments(draft, ["Tempo", "Tempo"]), /distinct adjustment/);
  assert.throws(() => selectOpponentAdjustments(draft, []), /at least one/);
});

test("the lead threat can only link to the exact adjustment validated for FM", () => {
  const program = 'root = OpponentRecommendation("Protect depth", [], [], [{"claim":"Two forwards attack space behind the line","basis":"Predicted"}], [{"key":"DefensiveLineBehaviour","value":"DropOff","reason":"Close the space behind","tradeOff":"Concede ground in front"}], {"key":"DefensiveLineBehaviour","value":"DropOff"})';
  const parsed = createParser(opponentContract.toJSONSchema()).parse(program);
  assert.deepEqual(parsed.meta.errors, []);
  const draft = opponentRecommendation.parse(parsed.root.props);
  assert.equal(leadAdjustmentKey(draft, draft.adjustments), "DefensiveLineBehaviour");
  assert.equal(leadAdjustmentKey(draft, []), undefined);
  assert.equal(leadAdjustmentKey(draft, [{ ...draft.adjustments[0], value: "StepUp" }]), undefined);
  assert.equal(leadAdjustmentKey({ ...draft, threats: [] }, draft.adjustments), undefined);
});

test("confirmation shows the FM labels for precisely the planned team instructions", () => {
  const tempo = { key: "Tempo", value: "HigherTempo", currentLabel: "Standard", proposedLabel: "Higher" };
  const line = { key: "DefensiveLineBehaviour", value: "DropOff", currentLabel: "Balanced", proposedLabel: "Drop Off" };
  const selected = selectOpponentAdjustments([tempo, line], [line.key]);
  const step = { action: "Team instruction", status: "Planned", subject: line.key, from: "DefensiveLineBehaviourNone", to: line.value };

  assert.deepEqual(reviewedOpponentChanges([tempo, line], selected, { steps: [step] }), [line]);
  assert.throws(() => reviewedOpponentChanges([tempo, line], selected, { steps: [] }), /dry run differs/);
  assert.throws(() => reviewedOpponentChanges([tempo, line], selected, { steps: [step, { ...step, subject: tempo.key }] }), /dry run differs/);
  assert.throws(() => reviewedOpponentChanges([tempo, line], selected, { steps: [{ ...step, to: tempo.value }] }), /dry run differs/);
  assert.throws(() => reviewedOpponentChanges([tempo, line], selected, {
    steps: [step, { action: "Tactic name", status: "Planned", to: "433 VS Villa" }],
  }), /dry run differs/);
});
