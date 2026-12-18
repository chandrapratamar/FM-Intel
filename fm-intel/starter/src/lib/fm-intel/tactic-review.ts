import type { EditResult, Proposal } from "./tactic-model";
import type { Tactics } from "./snapshot";
import type { OperationStatus } from "./operation-outcome";

export type TacticOutcome = {
  status: OperationStatus;
  message?: string;
  detail?: string;
  result: EditResult | null;
  tactics: Tactics | null;
};

export function completedTacticSteps(result: EditResult | null) {
  return result?.steps.filter((step) => step.status === "Done" && step.action !== "Switch slot") ?? [];
}

export function tacticChangeCount(count: number) {
  return `${count} ${count === 1 ? "change" : "changes"}`;
}

export function tacticReceiptGroups(result: EditResult | null, status: OperationStatus) {
  const steps = result?.steps ?? [];
  return [
    { label: "Failed", status: "failed", steps: steps.filter((step) => step.status === "Failed") },
    { label: status === "verified" ? "Applied" : "Reported applied", status: "applied", steps: completedTacticSteps(result) },
    { label: "Not attempted", status: "skipped", steps: steps.filter((step) => step.status === "Skipped" || step.status === "Planned") },
  ].filter((group) => group.steps.length > 0);
}

export type TacticReviewChange = {
  label: string;
  subject?: string;
  current: string | null;
  proposed: string | null;
};

export type TacticReview = {
  id: string;
  slot: Proposal["slots"][number];
  name: string;
  result: EditResult;
  settings: TacticReviewChange[];
  lineup: TacticReviewChange[];
  formations: {
    inPossession: { current: string | null; proposed: string };
    outOfPossession: { current: string | null; proposed: string };
  };
  selection?: {
    incoming: number[];
    outgoing: string[];
    ip: Record<number, string>;
    oop: Record<number, string>;
  };
};

type Option = { key: string; label: string };
type ReviewLabels = {
  mentalities: Option[];
  styles?: Option[];
  teamInstructions: (Option & { options: Option[] })[];
  formations: ReadonlyMap<string, string>;
  roles: ReadonlyMap<string, string>;
};

export function describeTacticReview(result: EditResult, labels: ReviewLabels) {
  const settings: TacticReviewChange[] = [];
  const lineup: TacticReviewChange[] = [];

  for (const step of result.steps) {
    if (step.status !== "Planned" || step.action === "Switch slot") continue;

    const change = {
      label: step.action,
      subject: step.subject ?? undefined,
      current: step.from ?? null,
      proposed: step.to ?? null,
    };
    const withLabels = (find: (key: string) => string | undefined) => ({
      ...change,
      current: change.current === null ? null : find(change.current) ?? change.current,
      proposed: change.proposed === null ? null : find(change.proposed) ?? change.proposed,
    });

    switch (step.action) {
      case "Style":
        settings.push(withLabels((key) => labels.styles?.find((option) => option.key === key)?.label));
        break;
      case "Mentality":
        settings.push(withLabels((key) => labels.mentalities.find((option) => option.key === key)?.label));
        break;
      case "Formation":
        settings.push(withLabels((key) => labels.formations.get(key)));
        break;
      case "Team instruction": {
        const setting = labels.teamInstructions.find((item) => item.key === step.subject);
        if (setting) {
          change.label = setting.label;
          change.subject = undefined;
        }
        settings.push(withLabels((key) => setting?.options.find((option) => option.key === key)?.label));
        break;
      }
      case "Pick":
        lineup.push({ ...change, label: "Starting XI selection" });
        break;
      case "Move":
        lineup.push({ ...change, label: "Position" });
        break;
      case "Role":
        lineup.push(withLabels((key) => labels.roles.get(key)));
        break;
      case "Lineup":
        lineup.push({ ...change, label: "Starting XI" });
        break;
      default:
        settings.push(change);
    }
  }

  return { settings, lineup };
}
