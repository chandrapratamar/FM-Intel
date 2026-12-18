import assert from "node:assert/strict";
import test from "node:test";
import { createParser } from "@openuidev/lang-core";
import { attributeFit, profileFilters, recruitment, recruitmentContract, searchFilters } from "./transfer-contract.ts";

test("OpenUI recruitment profiles translate to allowed FM filter values", () => {
  const program = 'root = RecruitmentPlan("Add defensive cover.", [{"position":"DC","role":"Centre-back","need":"Cover for the starting pair.","keyAttributes":["Pace","Positioning"],"preference":"Look for loans.","minAge":18,"maxAge":23,"move":"LoanOnly"}])';
  const parsed = createParser(recruitmentContract.toJSONSchema()).parse(program);
  assert.deepEqual(parsed.meta.errors, []);
  const { profiles } = recruitment.parse(parsed.root.props);
  assert.deepEqual(profileFilters(profiles[0]), {
    positions: ["DC"], positionFamiliarity: "Natural", minAge: 18, maxAge: 23,
    interestType: "LoanOnly", interestLevel: "SlightInterest",
  });
});

test("filter validation rejects invalid ages, unknown positions and embedded writes", () => {
  assert.equal(searchFilters.safeParse({ minAge: 25, maxAge: 20 }).success, false);
  assert.equal(searchFilters.safeParse({ positions: ["DEF"] }).success, false);
  assert.equal(searchFilters.safeParse({ positions: ["DC"], apply: true }).success, false);
});

test("fit preserves scouting ranges and reports unknown coverage", () => {
  assert.deepEqual(attributeFit({ Pace: "13-15", Passing: "?", Decisions: "16" }, ["Pace", "Passing", "Decisions"]),
    { count: 2, total: 3, low: 14.5, high: 15.5 });
  assert.deepEqual(attributeFit({ Pace: "?" }, ["Pace"]), { count: 0, total: 1, low: null, high: null });
});
