import assert from "node:assert/strict";
import test from "node:test";
import { createParser } from "@openuidev/lang-core";
import { normalizeTacticProgram, recommendation, tacticContract } from "./tactic-contract.ts";

test("OpenUI parses a recommendation with role and team instruction edits", () => {
  const program = 'root = TacticRecommendation("High press", "Protect the centre.", ["Quick full-backs"], ["Space behind"], "Positive", [{"index":1,"playerId":28124569,"ipRoleKey":"WingBack","oopRoleKey":"FullBack"}], [{"key":"Tempo","value":"HigherTempo"}])';
  const parsed = createParser(tacticContract.toJSONSchema()).parse(program);
  assert.equal(parsed.root?.typeName, "TacticRecommendation");
  assert.deepEqual(parsed.meta.errors, []);
  const draft = recommendation.parse(parsed.root.props);
  assert.equal(draft.changes[0].playerId, 28124569);
  assert.deepEqual(draft.instructions, [{ key: "Tempo", value: "HigherTempo" }]);
});

test("OpenUI parses a fresh recommendation with an exact two-phase system key", () => {
  const program = 'root = TacticRecommendation("Wide press", "Attack with two outlets.", ["Wide pace"], ["Space behind"], "Positive", [], [{"key":"Tempo","value":"HigherTempo"}], "433DMWide/4141DM")';
  const parsed = createParser(tacticContract.toJSONSchema()).parse(program);
  assert.deepEqual(parsed.meta.errors, []);
  const plan = recommendation.parse(parsed.root.props);
  assert.equal(plan.systemKey, "433DMWide/4141DM");
  assert.deepEqual(plan.changes, []);
});

test("recommendation requires tactical reasoning and a valid lineup index", () => {
  const incomplete = recommendation.safeParse({
    name: "High press", rationale: "", strengths: ["Width"], risks: ["Space behind"],
    mentalityKey: "Positive", changes: [{ index: 11, playerId: 28124569, ipRoleKey: "WingBack", oopRoleKey: "FullBack" }],
    instructions: [],
  });
  assert.equal(incomplete.success, false);
});


test("normalizes a single OpenUI code fence and a bare component call", () => {
  const fence = String.fromCharCode(96).repeat(3);
  const raw = 'TacticRecommendation("Title", "Reason", ["Strength"], ["Risk"], "Balanced", [], [])';
  assert.equal(normalizeTacticProgram(fence + "openui-lang\n" + raw + "\n" + fence), "root = " + raw);
  assert.equal(normalizeTacticProgram("root = " + raw), "root = " + raw);
});
