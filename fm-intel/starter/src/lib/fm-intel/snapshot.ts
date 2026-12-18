import { z } from "zod";

export const gameStatus = z.object({
  isGameRunning: z.boolean(),
  isSaveLoaded: z.boolean(),
  club: z.string().nullish(),
  clubId: z.number().int().positive().nullish(),
  gameDate: z.string().nullish(),
  isProcessing: z.boolean().nullish(),
});

export const fixture = z.object({
  date: z.iso.date(),
  competition: z.string().nullish(),
  venue: z.string(),
  opponent: z.string(),
  opponentClubId: z.number().int().positive().nullish(),
  isFriendly: z.boolean().optional(),
});

export const upcomingMatches = z.object({ upcoming: z.array(fixture) });

export function formatGameDate(date: string) {
  return new Intl.DateTimeFormat("en-GB", {
    day: "numeric", month: "short", year: "numeric", timeZone: "UTC",
  }).format(new Date(date + "T00:00:00Z"));
}

export function nextCompetitiveFixture(upcoming: z.infer<typeof fixture>[]) {
  return upcoming.filter((match) => !match.isFriendly).sort((a, b) => a.date.localeCompare(b.date))[0] ?? null;
}

export function fixtureIdentity(match: Fixture) {
  return JSON.stringify([match.date, match.opponent, match.competition, match.venue]);
}

export const tacticSummary = z.object({
  teamName: z.string(),
  slots: z.array(z.object({
    slot: z.number().int().min(1).max(3),
    name: z.string(),
    isActive: z.boolean(),
    effectiveness: z.object({ overall: z.string().optional() }).nullish(),
  })),
  active: z.object({
    inPossessionFormation: z.string().nullish(),
    outOfPossessionFormation: z.string().nullish(),
    mentality: z.string().nullish(),
  }),
});

export type Fixture = z.infer<typeof fixture>;
export type Tactics = z.infer<typeof tacticSummary>;
export type Overview = {
  club: string | null;
  clubId?: number | null;
  gameDate: string | null;
  status: "ready" | "processing" | "no-save" | "offline";
  fixture: Fixture | null;
  fixtureError?: string;
  fetchedAt: string;
};
