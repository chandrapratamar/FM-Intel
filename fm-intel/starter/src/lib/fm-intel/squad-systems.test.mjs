import { deepEqual, equal, ok } from "node:assert/strict";
import { test } from "node:test";
import { basePosition, formationChoices, rankSquadSystems } from "./squad-systems.ts";

const [ip] = formationChoices([{ key: "433DMWide", label: "4-3-3 MD" }]);
const [oop] = formationChoices([{ key: "4141DM", label: "4-1-4-1 MD" }]);
const rating = (value) => ({ key: "Role", label: "Role", rating: String(value) });

function fits(layout, ids, score = 15) {
  const table = new Map();
  layout.positions.forEach((position, index) => {
    const base = basePosition(position);
    if (!table.has(base)) table.set(base, new Map());
    table.get(base).set(ids[index], rating(score));
  });
  return table;
}

test("builds a different shape in each phase with one shared XI and goalkeeper", () => {
  const ids = Array.from({ length: 11 }, (_, index) => index + 1);
  const defending = [...ids];
  [defending[6], defending[9]] = [defending[9], defending[6]];
  const withBall = fits(ip, ids);
  const withoutBall = fits(oop, defending);
  withBall.get("GK").set(99, rating(20));

  const [system] = rankSquadSystems({ ip: [ip], oop: [oop] }, ids, { ip: withBall, oop: withoutBall });
  equal(system.key, "433DMWide/4141DM");
  deepEqual(system.lineup.map((player) => player.playerId).sort((a, b) => a - b), ids);
  equal(system.lineup[0].oop.position, "GK");
  ok(system.lineup.some((player) => player.ip.position !== player.oop.position));
});

test("uses the defensive XI as a starting point when the top attacking XI cannot defend the other shape", () => {
  const ids = Array.from({ length: 11 }, (_, index) => index + 1);
  const withBall = fits(ip, ids);
  withBall.get("ST").set(12, rating(20));
  const [system] = rankSquadSystems({ ip: [ip], oop: [oop] }, [...ids, 12], { ip: withBall, oop: fits(oop, ids) });
  deepEqual(system.lineup.map((player) => player.playerId).sort((a, b) => a - b), ids);
});

test("keeps mirrored centre-backs and strikers on the same side across phases when role fit is equal", () => {
  const [diamond] = formationChoices([{ key: "442DiamondNarrow", label: "Diamond" }]);
  const ids = Array.from({ length: 11 }, (_, index) => 11 - index);
  const [system] = rankSquadSystems({ ip: [diamond], oop: [diamond] }, ids,
    { ip: fits(diamond, ids), oop: fits(diamond, ids) });

  equal(system.lineup.length, 11);
  for (const player of system.lineup) {
    equal(player.oop.position, player.ip.position, `Player ${player.playerId} switches sides`);
  }
});

test("never fills a position with an unrated player or offers an unrecognized layout", () => {
  const ids = Array.from({ length: 11 }, (_, index) => index + 1);
  const withoutBall = fits(oop, ids);
  withoutBall.get("ST").set(11, rating(0));
  deepEqual(rankSquadSystems({ ip: [ip], oop: [oop] }, ids, { ip: fits(ip, ids), oop: withoutBall }), []);
  deepEqual(formationChoices([{ key: "SomeFutureShape", label: "4-1-4-1" }]), []);
});
