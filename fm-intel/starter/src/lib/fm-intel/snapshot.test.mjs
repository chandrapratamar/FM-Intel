import assert from "node:assert/strict";
import test from "node:test";
import { fixtureIdentity, nextCompetitiveFixture, upcomingMatches, tacticSummary } from "./snapshot.ts";

function fixture(date, opponent, isFriendly = false) {
  return { date, opponent, isFriendly, venue: "Home" };
}

test("shows the earliest competitive fixture without mutating the MCP rows", () => {
  const rows = [
    fixture("2026-09-23", "Everton"),
    fixture("2026-09-17", "Brentford", true),
    fixture("2026-09-19", "Aston Villa"),
  ];
  assert.equal(nextCompetitiveFixture(rows)?.opponent, "Aston Villa");
  assert.equal(rows[0].opponent, "Everton");
});

test("handles an empty schedule or friendlies only", () => {
  assert.equal(nextCompetitiveFixture([]), null);
  assert.equal(nextCompetitiveFixture([fixture("2026-09-17", "Brentford", true)]), null);
});

test("fixture identity survives refreshed metadata and distinguishes repeat fixtures", () => {
  const home = { ...fixture("2027-01-27", "Lech Poznań"), competition: "Champions League" };
  assert.equal(fixtureIdentity(home), fixtureIdentity({ ...home, opponentClubId: 42 }));
  assert.notEqual(fixtureIdentity(home), fixtureIdentity({ ...home, date: "2027-02-03" }));
  assert.notEqual(fixtureIdentity(home), fixtureIdentity({ ...home, venue: "Away" }));
  assert.notEqual(fixtureIdentity(home), fixtureIdentity({ ...home, opponent: "Venezia" }));
});

test("accepts upcoming MCP rows without an optional competition or friendly flag", () => {
  const { upcoming } = upcomingMatches.parse({
    upcoming: [{ date: "2026-09-19", opponent: "Aston Villa", venue: "Home" }],
  });
  assert.equal(nextCompetitiveFixture(upcoming)?.opponent, "Aston Villa");
});

test("projects only occupied tactic slots supplied by MCP", () => {
  const snapshot = tacticSummary.parse({
    teamName: "Tottenham",
    slots: [{ slot: 3, name: "Test", isActive: true, lineup: ["ignored"] }],
    active: { mentality: "Positive" },
  });
  assert.deepEqual(snapshot.slots, [{ slot: 3, name: "Test", isActive: true }]);
});
