import { z } from "zod/v4";
import type { Profile } from "./transfer-contract";
import type { RecruitmentCounts } from "./transfer-roster";
import type { OperationStatus } from "./operation-outcome";

const text = z.string().nullish();
export const finances = z.object({
  clubName: z.string(),
  currency: z.string(),
  transferBudget: z.number().nullish(),
  wages: z.object({ weeklyRemaining: z.number().nullish() }).nullish(),
});

const searchRule = z.object({ kind: text, name: text, comparison: text, value: text });
const gameFilters = z.object({
  quickFilters: z.array(z.string()).default([]),
  interestType: text,
  interestLevel: text,
  rules: z.array(searchRule).default([]),
});

export const searchResult = z.object({
  applied: z.boolean(),
  before: gameFilters,
  after: z.object({ filters: gameFilters }).nullish(),
  total: z.number().int().nonnegative().nullish(),
  notes: z.array(z.string()).nullish(),
});
export type GameFilters = z.infer<typeof gameFilters>;

const candidate = z.object({
  id: z.number().int().positive(), name: z.string(), age: z.number().nullish(), club: text,
  clubId: z.number().int().positive().nullish(),
  positions: text, bestPosition: text, bestRole: text, bestOutOfPossessionRole: text,
  gradeLabel: text, abilityStars: text, potentialStars: text,
  knowledge: text, knowledgeLevel: text, value: text, wage: text, recommendation: text,
  attributes: z.record(z.string(), z.record(z.string(), text)).nullish(),
});
export const candidateList = z.object({ count: z.number().int().nonnegative(),
  total: z.number().int().nonnegative().nullish(), players: z.array(candidate),
});
export type Candidate = z.infer<typeof candidate>;
export type CandidateList = z.infer<typeof candidateList>;
export type SearchView = { viewId: string; candidates: CandidateList; activeFilters: GameFilters };

export type SearchOutcome = {
  status: OperationStatus;
  view?: SearchView;
  activeFilters?: GameFilters;
  total?: number | null;
  message?: string;
  notes?: string[];
};

export const scoutingLists = z.object({
  shortlists: z.array(z.object({ name: z.string(), players: z.number().int().nonnegative(), isSelected: z.boolean().optional() })),
});
export type ScoutingLists = z.infer<typeof scoutingLists>;

export const shortlistResult = z.object({
  applied: z.boolean(), count: z.number().int(), choice: text,
  players: z.array(z.object({ playerId: z.number().int(), name: z.string(), isShortlisted: z.boolean().optional() })),
  notes: z.array(z.string()).nullish(),
});
export type ShortlistResult = z.infer<typeof shortlistResult>;
export type ShortlistOutcome = {
  status: OperationStatus;
  reportedIds: number[];
  verifiedIds: number[];
  message?: string;
  notes?: string[];
};

export type RecruitmentSnapshot = {
  squadCounts: RecruitmentCounts;
  budget: z.infer<typeof finances> | null;
};

export type TransferBrief = RecruitmentSnapshot & {
  program: string;
  profiles: Profile[];
  notices: string[];
};
