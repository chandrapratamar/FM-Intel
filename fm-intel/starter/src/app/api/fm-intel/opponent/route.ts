import { z } from "zod/v4";
import { analyseOpponent, reviewOpponent } from "@/lib/fm-intel/opponent";
import { applyTactic } from "@/lib/fm-intel/tactic-builder";
import { analysisStreamType, streamAnalysis } from "@/lib/fm-intel/analysis-stream";

export const runtime = "nodejs";

const input = z.discriminatedUnion("action", [
  z.object({ action: z.literal("analyse") }),
  z.object({ action: z.literal("apply"), reviewId: z.uuid() }),
  z.object({ action: z.literal("review"), draftId: z.uuid(), keys: z.array(z.string().min(1).max(100)).min(1).max(6),
    slot: z.number().int().min(1).max(3), name: z.string().trim().min(1).max(80) }),
]);

export async function POST(request: Request) {
  const origin = request.headers.get("origin");
  if (origin !== "http://127.0.0.1:3190" && origin !== "http://localhost:3190") {
    return Response.json({ message: "Open this action from the local FM Intel workspace." }, { status: 403 });
  }

  const inputResult = input.safeParse(await request.json().catch(() => null));
  if (!inputResult.success) return Response.json({ message: "Invalid opponent request." }, { status: 400 });
  const action = inputResult.data;
  try {
    if (action.action === "analyse") {
      if (request.headers.get("accept") === analysisStreamType) {
        return streamAnalysis(request, analyseOpponent, "FM or OpenUI returned an incomplete opponent briefing.");
      }
      return Response.json(await analyseOpponent(request.signal));
    }
    if (action.action === "review") return Response.json(await reviewOpponent(action.draftId, action.keys, action.slot, action.name));
    return Response.json(await applyTactic(action.reviewId));
  } catch (error) {
    if (error instanceof z.ZodError) console.error("FM Intel opponent contract:", error.issues.slice(0, 4));
    const message = error instanceof z.ZodError ? "FM or OpenUI returned an incomplete opponent briefing." :
      error instanceof Error ? error.message : "The opponent request failed.";
    console.warn("FM Intel opponent %s failed: %s", action.action, message);
    return Response.json({ message }, { status: 422 });
  }
}
