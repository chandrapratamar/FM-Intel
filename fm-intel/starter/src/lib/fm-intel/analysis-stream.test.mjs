import assert from "node:assert/strict";
import test from "node:test";
import { analysisStreamType, requestAnalysis, streamAnalysis } from "./analysis-stream.ts";

test("renders a preview before the validated result is available", async (t) => {
  let finish;
  const waiting = new Promise((resolve) => { finish = resolve; });
  t.mock.method(globalThis, "fetch", async () => streamAnalysis(new Request("http://localhost/analysis"), async (_, publish) => {
    publish({ detail: "Squad loaded", facts: [{ label: "Available players", value: "19" }] });
    publish('root = TacticRecommendation("High press",');
    await waiting;
    return { id: "validated-draft" };
  }, "Analysis failed."));

  let show;
  const preview = new Promise((resolve) => { show = resolve; });
  const progress = [];
  const result = requestAnalysis("/analysis", { action: "analyse" }, show, (update) => progress.push(update));
  assert.equal(await preview, 'root = TacticRecommendation("High press",');
  assert.deepEqual(progress, [{ detail: "Squad loaded", facts: [{ label: "Available players", value: "19" }] }]);
  finish();
  assert.deepEqual(await result, { id: "validated-draft" });
});

test("rejects a truncated stream even when it delivered preview text", async (t) => {
  t.mock.method(globalThis, "fetch", async () => new Response('{"type":"program","chunk":"partial"}\n', {
    headers: { "Content-Type": analysisStreamType },
  }));
  const seen = [];
  await assert.rejects(requestAnalysis("/analysis", { action: "analyse" }, (program) => seen.push(program)),
    /before FM Intel returned a validated result/);
  assert.deepEqual(seen, ["partial"]);
});
