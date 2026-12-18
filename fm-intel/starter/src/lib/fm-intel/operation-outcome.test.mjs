import { deepEqual, equal } from "node:assert/strict";
import { test } from "node:test";
import { shortlistOutcomeStatus } from "./operation-outcome.ts";
import { completedTacticSteps, tacticChangeCount, tacticReceiptGroups } from "./tactic-review.ts";

test("shortlist success requires independent readback of every requested player", () => {
  equal(shortlistOutcomeStatus(3, 3, 3), "verified");
  equal(shortlistOutcomeStatus(3, 3, 2), "unverified");
  equal(shortlistOutcomeStatus(3, 2, 1), "partial");
  equal(shortlistOutcomeStatus(3, 0, 0), "unverified");
});

test("completed tactic change totals exclude switching slots and uncompleted steps", () => {
  const tempo = { action: "Team instruction", subject: "Tempo", status: "Done" };
  const steps = [
    { action: "Switch slot", status: "Done" },
    tempo,
    { action: "Formation", status: "Unchanged" },
    { action: "Role", status: "Failed" },
    { action: "Pick", status: "Skipped" },
  ];
  deepEqual(completedTacticSteps({ steps }), [tempo]);
  deepEqual(completedTacticSteps(null), []);
});

test("partial receipts expose the failed and skipped steps alongside reported changes", () => {
  const applied = { action: "Team instruction", subject: "Tempo", status: "Done" };
  const failed = { action: "Role", status: "Failed", detail: "FM refused the role." };
  const skipped = { action: "Move", status: "Skipped" };
  const result = { steps: [
    { action: "Switch slot", status: "Done" }, applied, failed, skipped,
    { action: "Formation", status: "Unchanged" },
  ] };
  deepEqual(tacticReceiptGroups(result, "partial"), [
    { label: "Failed", status: "failed", steps: [failed] },
    { label: "Reported applied", status: "applied", steps: [applied] },
    { label: "Not attempted", status: "skipped", steps: [skipped] },
  ]);
  deepEqual(tacticReceiptGroups({ steps: [applied] }, "verified"), [
    { label: "Applied", status: "applied", steps: [applied] },
  ]);
  deepEqual(tacticReceiptGroups(null, "unverified"), []);
  equal(tacticChangeCount(1), "1 change");
  equal(tacticChangeCount(2), "2 changes");
});
