import type { OpponentAdjustment } from "@/lib/fm-intel/opponent-contract";
import type { EditResult, Proposal } from "@/lib/fm-intel/tactic-model";
import { completedTacticSteps, tacticChangeCount, tacticReceiptGroups } from "@/lib/fm-intel/tactic-review";
import type { TacticOutcome } from "@/lib/fm-intel/tactic-review";
import { OperationReceipt } from "./operation-receipt";
import type { ReceiptFact } from "./operation-receipt";
import styles from "./operation-receipt.module.css";

function settingLabel(value: string) {
  return value.replace(/([a-z0-9])([A-Z])/g, "$1 $2").replace(/([A-Z])([A-Z][a-z])/g, "$1 $2");
}

function ReceiptChange({ step, adjustments }: { step: EditResult["steps"][number]; adjustments?: OpponentAdjustment[] }) {
  const teamInstruction = step.action === "Team instruction";
  const adjustment = teamInstruction
    ? adjustments?.find((item) => item.key === step.subject && item.value === step.to)
    : undefined;
  const label = adjustment?.settingLabel ?? (teamInstruction && step.subject ? settingLabel(step.subject) : step.action);
  const enumValue = teamInstruction || ["Style", "Mentality", "Role", "Player instruction"].includes(step.action);
  const previous = adjustment?.currentLabel ?? (enumValue && step.from ? settingLabel(step.from) : step.from);
  const proposed = adjustment?.proposedLabel ?? (enumValue && step.to ? settingLabel(step.to) : step.to);
  return <li>
    <div><strong>{label}</strong>{!teamInstruction && step.subject ? " · " + step.subject : ""}</div>
    {proposed && <div>{previous && <>{previous} → </>}{proposed}</div>}
    {step.detail && <p>{step.detail}</p>}
  </li>;
}

export function TacticReceipt({ outcome, slot, adjustments }: {
  outcome: TacticOutcome; slot: Proposal["slots"][number]; adjustments?: OpponentAdjustment[];
}) {
  const active = outcome.tactics?.slots.find((item) => item.isActive);
  const destination = outcome.tactics?.slots.find((item) => item.slot === slot.slot) ?? slot;
  const completed = completedTacticSteps(outcome.result);
  const groups = tacticReceiptGroups(outcome.result, outcome.status);
  const facts: ReceiptFact[] = [];
  if (active) facts.push({ label: "Active at readback", value: "Slot " + active.slot });
  if (active?.slot === slot.slot && !adjustments && outcome.tactics) {
    const { inPossessionFormation, outOfPossessionFormation, mentality } = outcome.tactics.active;
    if (inPossessionFormation) facts.push({ label: "In possession", value: inPossessionFormation });
    if (outOfPossessionFormation) facts.push({ label: "Out of possession", value: outOfPossessionFormation });
    if (mentality) facts.push({ label: "Mentality", value: mentality });
  }
  const title = outcome.status === "verified"
    ? completed.length ? `${tacticChangeCount(completed.length)} verified in Slot ${slot.slot}` : `Slot ${slot.slot} verified`
    : outcome.status === "partial" ? `Slot ${slot.slot} partly updated` : `Slot ${slot.slot} update unverified`;
  const changes = groups.length ? <div className={styles.tacticChanges} role="region" aria-label="Tactic change results" tabIndex={0}>
    {groups.map((group) => <section key={group.status} data-result={group.status}>
      <h4>{group.label} · {group.steps.length}</h4>
      <ul>
        {group.steps.map((step, index) => <ReceiptChange key={index} step={step} adjustments={adjustments} />)}
      </ul>
    </section>)}
  </div> : null;

  return <OperationReceipt status={outcome.status} title={title} destination={destination.name} facts={facts} focus
    message={outcome.message} summaryContent={changes} detailLabel="View FM change log">
    {outcome.result || outcome.detail ? <>
      {outcome.detail && <p>{outcome.detail}</p>}
      {outcome.result?.notes.map((note, index) => <p key={index}>{note}</p>)}
      {outcome.result?.steps.length ? <ol>{outcome.result.steps.map((step, index) => <li key={index}>
        <b>{step.status}</b> {step.action}{step.subject && " · " + step.subject}
        {step.to && <div>{step.from ? step.from + " → " : ""}{step.to}</div>}
        {step.detail && <p>{step.detail}</p>}
      </li>)}</ol> : null}
    </> : null}
  </OperationReceipt>;
}
