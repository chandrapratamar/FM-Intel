import { z } from "zod";
import { analyseSquad, applyTactic, reviewTactic } from "@/lib/fm-intel/tactic-builder";
import { tacticMode } from "@/lib/fm-intel/tactic-contract";
import { analysisStreamType, streamAnalysis } from "@/lib/fm-intel/analysis-stream";

export const runtime = "nodejs";

const input = z.discriminatedUnion("action", [
  z.object({ action: z.literal("analyse"), mode: tacticMode.default("build") }),
  z.object({ action: z.literal("review"), draftId: z.uuid(), slot: z.number().int().min(1).max(3), name: z.string().trim().min(1).max(80) }),
  z.object({ action: z.literal("apply"), reviewId: z.uuid() }),
]);

export async function POST(request: Request) {
  const origin = request.headers.get("origin");
  if (origin !== "http://127.0.0.1:3190" && origin !== "http://localhost:3190") {
    return Response.json({ message: "Open this action from the local FM Intel workspace." }, { status: 403 });
  }
  const parsed = input.safeParse(await request.json().catch(() => null));
  if (!parsed.success) return Response.json({ message: "Invalid tactic request." }, { status: 400 });

  try {
    const action = parsed.data;
    if (action.action === "analyse") {
      if (request.headers.get("accept") === analysisStreamType) {
        return streamAnalysis(request, (signal, publish) => analyseSquad(action.mode, signal, publish),
          "FM or OpenUI returned incomplete tactic data.");
      }
      return Response.json(await analyseSquad(action.mode, request.signal));
    }
    if (action.action === "review") return Response.json(await reviewTactic(action.draftId, action.slot, action.name));
    return Response.json(await applyTactic(action.reviewId));
  } catch (error) {
    if (error instanceof z.ZodError) console.error("FM Intel tactic contract:", error.issues.slice(0, 4));
    const message = error instanceof z.ZodError
      ? "FM or OpenUI returned incomplete tactic data. Open the Tactics screen in FM and try again."
      : error instanceof Error ? error.message : "This tactic action failed.";
    console.warn("FM Intel %s failed: %s", parsed.data.action, message);
    return Response.json({ message }, { status: 422 });
  }
}
