import { deepEqual } from "node:assert/strict";
import { test } from "node:test";
import { recruitmentRoster } from "./transfer-roster.ts";

test("recruitment uses the 19 players with the club, including two incoming loans", () => {
  const permanent = Array.from({ length: 17 }, (_, index) => ({ id: index + 1 }));
  const incoming = [{ id: 18, loan: { isOutgoing: false } }, { id: 19, loan: { isOutgoing: false } }];
  const outgoing = Array.from({ length: 6 }, (_, index) => ({ id: index + 20, loan: { isOutgoing: true } }));
  const roster = recruitmentRoster([...permanent, ...incoming, ...outgoing]);

  deepEqual(roster.current, [...permanent, ...incoming]);
  deepEqual(roster.counts, { withClub: 19, loanedOut: 6, unverifiedLoans: 0 });
});

test("injuries affect available cover and unverified loans stay out of depth", () => {
  const roster = recruitmentRoster([
    { id: 1, loan: null },
    { id: 2, isInjured: true, loan: { isOutgoing: false } },
    { id: 3, loan: { isOutgoing: true } },
    { id: 4, loan: {} },
  ]);

  deepEqual([...roster.currentIds], [1, 2]);
  deepEqual([...roster.availableIds], [1]);
  deepEqual(roster.counts, { withClub: 2, loanedOut: 1, unverifiedLoans: 1 });
});
