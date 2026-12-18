import { deepEqual } from "node:assert/strict";
import { test } from "node:test";
import { describeTacticReview } from "./tactic-review.ts";

const labels = {
  mentalities: [{ key: "Positive", label: "Positif" }, { key: "Attacking", label: "Offensif" }],
  teamInstructions: [{ key: "Tempo", label: "Rythme", options: [{ key: "HigherTempo", label: "Plus élevé" }] }],
  formations: new Map([["4231DMWide", "4-2-3-1 MD large"]]),
  roles: new Map([["Winger", "Ailier"], ["InsideForward", "Attaquant intérieur"]]),
};

test("review displays only planned changes with FM option labels", () => {
  const result = { steps: [
    { status: "Planned", action: "Mentality", from: "Positive", to: "Attacking" },
    { status: "Unchanged", action: "Team instruction", subject: "Tempo", from: "HigherTempo", to: "HigherTempo" },
    { status: "Planned", action: "Pick", subject: "slot 4", from: "Mikey Moore", to: "Arda Güler" },
    { status: "Planned", action: "Role", subject: "Arda Güler (in possession, AML)", from: "Winger", to: "InsideForward" },
  ] };

  deepEqual(describeTacticReview(result, labels), {
    settings: [{ label: "Mentality", subject: undefined, current: "Positif", proposed: "Offensif" }],
    lineup: [
      { label: "Starting XI selection", subject: "slot 4", current: "Mikey Moore", proposed: "Arda Güler" },
      { label: "Role", subject: "Arda Güler (in possession, AML)", current: "Ailier", proposed: "Attaquant intérieur" },
    ],
  });
});

test("review leaves inactive slot values unknown and shows the proposed formation and XI", () => {
  const result = { steps: [
    { status: "Planned", action: "Switch slot", from: "slot 1", to: "slot 2" },
    { status: "Planned", action: "Formation", subject: "in possession", to: "4231DMWide" },
    { status: "Planned", action: "Team instruction", subject: "Tempo", to: "HigherTempo" },
    { status: "Planned", action: "Lineup", to: "11 players" },
  ] };

  deepEqual(describeTacticReview(result, labels), {
    settings: [
      { label: "Formation", subject: "in possession", current: null, proposed: "4-2-3-1 MD large" },
      { label: "Rythme", subject: undefined, current: null, proposed: "Plus élevé" },
    ],
    lineup: [{ label: "Starting XI", subject: undefined, current: null, proposed: "11 players" }],
  });
});
