import { createLibrary, defineComponent } from "@openuidev/lang-core";
import { z } from "zod/v4";
import type { Fixture } from "./snapshot";
import type { ActiveTactic, EditResult } from "./tactic-model";

const finding = z.object({
  claim: z.string().min(1).max(230),
  basis: z.enum(["Observed", "Predicted", "Inference"]),
});
const findings = z.array(finding).max(4);

export const opponentRecommendation = z.object({
  summary: z.string().min(1).max(620),
  strengths: findings,
  weaknesses: findings,
  threats: z.array(finding.extend({ playerId: z.number().int().positive().optional() })).max(4),
  adjustments: z.array(z.object({
    key: z.string().min(1).max(100),
    value: z.string().min(1).max(100),
    reason: z.string().min(1).max(240),
    tradeOff: z.string().min(1).max(240),
  })).max(6),
  leadAdjustment: z.object({ key: z.string().min(1).max(100), value: z.string().min(1).max(100) }).optional(),
});

export const opponentDefinition = {
  name: "OpponentRecommendation",
  description: "Match preparation for one next opponent. Separate historical observations, predictions and tactical inferences.",
  props: opponentRecommendation,
};

export const opponentContract = createLibrary({
  root: opponentDefinition.name,
  components: [defineComponent({ ...opponentDefinition, component: null })],
});

export type OpponentAdjustment = {
  key: string; value: string; settingLabel: string; currentLabel: string; proposedLabel: string;
  reason: string; tradeOff: string;
};

export type PredictedOpponentPlayer = {
  name: string;
  playerId?: number;
  position?: string;
  role?: string;
  outOfPossessionPosition?: string;
  outOfPossessionRole?: string;
};

export type OpponentProposal = {
  id: string;
  fixture: Fixture;
  program: string;
  name: string;
  adjustments: OpponentAdjustment[];
  leadAdjustmentKey?: string;
  slots: ActiveTactic["slots"];
  warnings: string[];
  threatPlayers?: Record<number, string>;
  predictedShape?: string;
  predictedOutOfPossessionShape?: string;
  predictedLineup?: PredictedOpponentPlayer[];
  likelyStyle?: string;
};

export function leadAdjustmentKey(recommendation: z.infer<typeof opponentRecommendation>, adjustments: OpponentAdjustment[]) {
  const link = recommendation.leadAdjustment;
  if (!recommendation.threats.length || !link) return undefined;
  return adjustments.find(({ key, value }) => key === link.key && value === link.value)?.key;
}

export type OpponentReview = {
  id: string;
  slot: ActiveTactic["slots"][number];
  name: string;
  result: EditResult;
  changes: OpponentAdjustment[];
};

export function selectOpponentAdjustments(adjustments: OpponentAdjustment[], keys: string[]) {
  if (!keys.length || new Set(keys).size !== keys.length) {
    throw new Error("Select at least one distinct adjustment.");
  }
  const selected = adjustments.filter((adjustment) => keys.includes(adjustment.key));
  if (selected.length !== keys.length) throw new Error("An adjustment is outside this opponent draft.");
  return Object.fromEntries(selected.map(({ key, value }) => [key, value]));
}

export function reviewedOpponentChanges(
  adjustments: OpponentAdjustment[], selected: Record<string, string>, result: EditResult,
) {
  const changes = adjustments.filter(({ key, value }) => selected[key] === value);
  const steps = result.steps;
  if (changes.length !== Object.keys(selected).length || steps.length !== changes.length ||
    changes.some(({ key, value }) => !steps.some((step) =>
      step.action === "Team instruction" && step.status === "Planned" && step.subject === key && step.to === value))) {
    throw new Error("FM's dry run differs from the selected changes. Refresh and analyse the opponent again.");
  }
  return changes;
}

