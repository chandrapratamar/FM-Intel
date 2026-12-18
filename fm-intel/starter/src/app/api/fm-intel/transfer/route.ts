import { z } from "zod/v4";
import { searchFilters } from "@/lib/fm-intel/transfer-contract";
import { analysisStreamType, streamAnalysis } from "@/lib/fm-intel/analysis-stream";
import { analyseSquadNeeds, confirmSearch, confirmShortlist, readShortlists, reviewSearch, reviewShortlist } from "@/lib/fm-intel/transfer";

export const runtime = "nodejs";

const input = z.discriminatedUnion("action", [
  z.strictObject({ action: z.literal("analyse") }),
  z.strictObject({ action: z.literal("reviewSearch"), filters: searchFilters }),
  z.strictObject({ action: z.literal("search"), id: z.uuid() }),
  z.strictObject({ action: z.literal("lists") }),
  z.strictObject({ action: z.literal("reviewShortlist"), viewId: z.uuid(),
    playerIds: z.array(z.number().int().positive()).min(1).max(3), shortlist: z.string().min(1).max(120) }),
  z.strictObject({ action: z.literal("shortlist"), id: z.uuid() }),
]);

export async function POST(request: Request) {
  const origin = request.headers.get("origin");
  if (origin !== "http://127.0.0.1:3190" && origin !== "http://localhost:3190") {
    return Response.json({ message: "Open this action from the local FM Intel workspace." }, { status: 403 });
  }
  const parsed = input.safeParse(await request.json().catch(() => null));
  if (!parsed.success) {
    return Response.json({ message: parsed.error.issues[0]?.message ?? "Invalid Transfer Room request." }, { status: 400 });
  }
  const action = parsed.data;
  try {
    switch (action.action) {
      case "analyse":
        if (request.headers.get("accept") === analysisStreamType) {
          return streamAnalysis(request, analyseSquadNeeds, "FM or OpenUI returned incomplete Transfer Room data.");
        }
        return Response.json(await analyseSquadNeeds(request.signal));
      case "reviewSearch": return Response.json(await reviewSearch(action.filters));
      case "search": return Response.json(await confirmSearch(action.id));
      case "lists": return Response.json(await readShortlists());
      case "reviewShortlist": return Response.json(await reviewShortlist(action.viewId, action.playerIds, action.shortlist));
      case "shortlist": return Response.json(await confirmShortlist(action.id));
    }
  } catch (error) {
    if (error instanceof z.ZodError) console.error("FM Intel transfer contract:", error.issues.slice(0, 4));
    const message = error instanceof z.ZodError ? "FM or OpenUI returned incomplete Transfer Room data." :
      error instanceof Error ? error.message : "The Transfer Room request failed.";
    console.warn("FM Intel transfer %s failed: %s", action.action, message);
    return Response.json({ message }, { status: 422 });
  }
}
