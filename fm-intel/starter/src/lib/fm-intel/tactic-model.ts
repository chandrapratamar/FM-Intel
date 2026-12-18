import { z } from "zod/v4";

const key = z.string().min(1).max(100);
export const roleFit = z.object({
  roles: z.array(z.object({
    key: key.nullish(), role: z.string().nullish(),
    players: z.array(z.object({ playerId: z.number().int(), rating: z.string() })),
  })),
});
const instruction = z.object({ key, label: z.string().nullish(), locked: z.boolean().optional() });
const option = z.object({ key, label: z.string() });
const phase = z.object({
  position: key, roleKey: key, role: z.string().nullish(), rating: z.string().nullish(),
  instructions: z.array(instruction).optional(),
  roleOptions: z.array(z.object({ key: key.nullish(), role: z.string(), rating: z.string().nullish() })),
});

export const activeTactic = z.object({
  teamName: z.string(),
  slots: z.array(z.object({ slot: z.number().int().min(1).max(3), name: z.string(), isActive: z.boolean() })),
  active: z.object({
    inPossessionFormation: z.string(), outOfPossessionFormation: z.string(),
    inPossessionFormationKey: key, outOfPossessionFormationKey: key,
    mentalityKey: key, styleKey: z.string().nullish(),
    teamInstructions: z.record(z.string(), z.string().nullable()),
    lineup: z.array(z.object({
      index: z.number().int(), playerId: z.number().int(), playerName: z.string(),
      inPossession: phase, outOfPossession: phase,
    })).length(11),
  }),
});

const lineupSlot = activeTactic.shape.active.shape.lineup.element;
const snapshotPhase = phase.extend({ roleKey: key.nullish(), roleOptions: phase.shape.roleOptions.optional() });
export const tacticSnapshot = activeTactic.extend({
  active: activeTactic.shape.active.extend({
    lineup: z.array(lineupSlot.extend({
      playerId: z.number().int().nullish(), playerName: z.string().nullish(),
      inPossession: snapshotPhase, outOfPossession: snapshotPhase,
    })),
  }),
});

export const tacticOptions = z.object({
  mentalities: z.array(option),
  styles: z.array(option).optional(),
  formations: z.object({ inPossession: z.array(option), outOfPossession: z.array(option) }).optional(),
  teamInstructions: z.array(z.object({ ...option.shape, options: z.array(option) })),
});

export const squadSchema = z.object({
  teamName: z.string(),
  players: z.array(z.object({
    id: z.number().int(), name: z.string(), positions: z.string().nullish(),
    age: z.number().nullish(), condition: z.number().nullish(), isInjured: z.boolean().optional(),
    attributes: z.record(z.string(), z.record(z.string(), z.string().nullish())).nullish(),
    seasonStats: z.record(z.string(), z.unknown()).nullish(),
    loan: z.object({ isOutgoing: z.boolean().nullish() }).nullish(),
  })),
});

export const editResult = z.object({
  slot: z.number().int(), applied: z.boolean(),
  steps: z.array(z.object({
    action: z.string(), status: z.string(),
    subject: z.string().nullish(), from: z.string().nullish(), to: z.string().nullish(), detail: z.string().nullish(),
  })),
  notes: z.array(z.string()),
});

export type ActiveTactic = z.infer<typeof activeTactic>;
export type EditResult = z.infer<typeof editResult>;

export type Proposal = {
  program: string;
  notice?: string;
  id: string;
  name: string;
  formation: { inPossession: string; outOfPossession: string };
  mentality: string;
  style?: string;
  lineup: {
    playerId: number; name: string;
    ip: { position: string; role: string; rating: string | null; instructions: string[] };
    oop: { position: string; role: string; rating: string | null; instructions: string[] };
  }[];
  instructions: { name: string; value: string }[];
  slots: ActiveTactic["slots"];
};
