import { createLibrary, defineComponent } from "@openuidev/lang-core";
import { z } from "zod/v4";

export const positions = ["GK", "DR", "DC", "DL", "WBR", "WBL", "DM", "MR", "MC", "ML", "AMR", "AMC", "AML", "ST"] as const;
export const familiarity = ["Natural", "Accomplished", "Competent", "Able", "Unable"] as const;
export const quickFilters = ["TransferListed", "ListedForLoan", "OutOfContract", "ContractExpiring", "HomeGrown",
  "Unhappy", "TwoFooted", "Goalkeepers", "Defenders", "Midfielders", "Attackers", "HighKnowledge", "NoWorkPermitNeeded"] as const;
export const grades = ["A+", "A", "A-", "B+", "B", "B-", "C+", "C", "C-", "D", "E", "F"] as const;
export const interestTypes = ["TransferOrLoan", "TransferOnly", "LoanOnly", "NotConsidered"] as const;
export const interestLevels = ["Interested", "SlightInterest", "Doubtful"] as const;
export const attributes = ["Acceleration", "Pace", "Anticipation", "Positioning", "Decisions", "Passing", "Composure",
  "FirstTouch", "Tackling", "Marking", "JumpingReach", "Strength", "Stamina", "WorkRate", "Vision",
  "Crossing", "Dribbling", "Finishing", "Movement", "Reflexes", "Handling", "OneOnOnes"] as const;

const age = z.number().int().min(15).max(45);
export const searchFilters = z.strictObject({
  positions: z.array(z.enum(positions)).max(positions.length).optional(),
  positionFamiliarity: z.enum(familiarity).optional(),
  minAge: age.optional(), maxAge: age.optional(),
  quickFilters: z.array(z.enum(quickFilters)).max(quickFilters.length).optional(),
  minScoutingGrade: z.enum(grades).optional(),
  interestType: z.enum(interestTypes).optional(), interestLevel: z.enum(interestLevels).optional(),
}).refine((filters) => filters.minAge === undefined || filters.maxAge === undefined || filters.minAge <= filters.maxAge,
  { message: "Minimum age must be at or below maximum age.", path: ["maxAge"] });
export type SearchFilters = z.infer<typeof searchFilters>;

export const profileSchema = z.object({
  position: z.enum(positions), role: z.string().min(1).max(80),
  need: z.string().min(1).max(360),
  keyAttributes: z.array(z.enum(attributes)).min(1).max(6),
  preference: z.string().max(220),
  minAge: age, maxAge: age,
  move: z.enum(interestTypes),
}).refine((profile) => profile.minAge <= profile.maxAge, { message: "Invalid age range." });
export type Profile = z.infer<typeof profileSchema>;

export const recruitment = z.object({
  summary: z.string().min(1).max(680),
  profiles: z.array(profileSchema).max(4),
});

export const recruitmentDefinition = {
  name: "RecruitmentPlan",
  description: "A concise squad-needs briefing with recruitment profiles based on observed squad coverage.",
  props: recruitment,
};

export const recruitmentContract = createLibrary({
  root: recruitmentDefinition.name,
  components: [defineComponent({ ...recruitmentDefinition, component: null })],
});

export function profileFilters(profile: Profile): SearchFilters {
  return { positions: [profile.position], positionFamiliarity: "Natural", minAge: profile.minAge, maxAge: profile.maxAge,
    interestType: profile.move, interestLevel: "SlightInterest" };
}

export function attributeFit(values: Record<string, string | null | undefined>, required: readonly string[]) {
  const ranges = [...new Set(required)].flatMap((key) => {
    const value = values[key]?.trim();
    const match = /^(\d{1,2})(?:\s*[-–]\s*(\d{1,2}))?$/.exec(value ?? "");
    if (!match) return [];
    const low = Number(match[1]);
    const high = Number(match[2] ?? match[1]);
    return low >= 1 && high <= 20 && low <= high ? [[low, high]] : [];
  });
  const count = ranges.length;
  return { count, total: new Set(required).size,
    low: count ? ranges.reduce((sum, range) => sum + range[0], 0) / count : null,
    high: count ? ranges.reduce((sum, range) => sum + range[1], 0) / count : null };
}
