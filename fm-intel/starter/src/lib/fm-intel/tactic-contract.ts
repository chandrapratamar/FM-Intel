import { createLibrary, defineComponent } from "@openuidev/lang-core";
import { z } from "zod/v4";

const change = z.object({
  index: z.number().int().min(0).max(10),
  playerId: z.number().int().positive(),
  ipRoleKey: z.string(), oopRoleKey: z.string(),
});

export const recommendation = z.object({
  name: z.string().min(1).max(80),
  rationale: z.string().min(1).max(700),
  strengths: z.array(z.string().max(220)).min(1).max(4),
  risks: z.array(z.string().max(220)).min(1).max(4),
  mentalityKey: z.string(),
  changes: z.array(change).max(5),
  instructions: z.array(z.object({ key: z.string(), value: z.string() })).max(6),
  systemKey: z.string().min(1).optional(),
});

export const tacticMode = z.enum(["build", "improve"]);
export type TacticMode = z.infer<typeof tacticMode>;

export const tacticDefinition = {
  name: "TacticRecommendation",
  description: "One squad-based tactic: strengths, trade-offs, team settings and either a fresh system key or edits to the active XI.",
  props: recommendation,
};

export const tacticContract = createLibrary({ root: tacticDefinition.name,
  components: [defineComponent({ ...tacticDefinition, component: null })] });

export function normalizeTacticProgram(response: string, root = "TacticRecommendation", streaming = false) {
  const program = response.trim();
  const fenced = /^```(?:openui(?:lang)?|openui-lang)?\s*\r?\n([\s\S]*?)\r?\n```$/i.exec(program);
  const body = (fenced?.[1] ?? (streaming ? program.replace(/^\x60{3}(?:openui(?:lang)?|openui-lang)?\s*\r?\n/i, "") : program)).trim();
  return body.slice(0, root.length) === root && body.slice(root.length).trimStart().startsWith("(") ? "root = " + body : body;
}
