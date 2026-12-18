import { z } from "zod/v4";

const count = z.number().int().min(0).max(100_000);
const elapsed = z.number().int().min(0).max(900_000);
const diagnostic = z.strictObject({
  traceId: z.uuid(),
  root: z.enum(["TacticRecommendation", "OpponentRecommendation", "RecruitmentPlan"]),
  webView: z.boolean(),
  chunks: count, reads: count, firstChunkMs: elapsed, lastChunkMs: elapsed,
  firstVisibleMs: elapsed, visibleUpdates: count,
  committedUpdates: count, parsed: z.boolean(), documentVisible: z.boolean(),
  firstTacticPreviewMs: elapsed.optional(),
  firstEvidencePreviewMs: elapsed.optional(),
});

export async function POST(request: Request) {
  const origin = request.headers.get("origin");
  if (origin !== "http://127.0.0.1:3190" && origin !== "http://localhost:3190") {
    return new Response(null, { status: 403 });
  }
  const result = diagnostic.safeParse(await request.json().catch(() => null));
  if (!result.success) return new Response(null, { status: 400 });
  console.info("FM Intel analysis display: %s", JSON.stringify(result.data));
  return new Response(null, { status: 204 });
}
