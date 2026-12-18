import assert from "node:assert/strict";
import test from "node:test";
import { streamTacticProgram } from "./tactic-generation.ts";

function stream(chunks) {
  return new Response(chunks.map((chunk) => "data: " + JSON.stringify(chunk) + "\n\n").join("") + "data: [DONE]\n\n", {
    headers: { "Content-Type": "text/event-stream" },
  });
}

test("a token-limited stream clears the incomplete preview when retrying the free fallback", async (t) => {
  const models = [];
  const preview = [];
  t.mock.method(globalThis, "fetch", async (_url, options) => {
    const { model } = JSON.parse(options.body);
    models.push(model);
    if (models.length === 1) {
      return stream([{ choices: [{ index: 0, delta: { role: "assistant", content: 'root = TacticRecommendation("Incomplete' }, finish_reason: "length" }] }]);
    }
    return stream([
      { choices: [{ index: 0, delta: { role: "assistant", content: 'root = TacticRecommendation("Test")' }, finish_reason: null }] },
      { choices: [{ index: 0, delta: {}, finish_reason: "stop" }] },
    ]);
  });

  const result = await streamTacticProgram("synthetic-test-key", "google/gemini-4-hydrogen-free", "test", {}, undefined,
    (chunk) => preview.push(chunk));
  assert.equal(result.program, 'root = TacticRecommendation("Test")');
  assert.equal(result.usedFallback, true);
  assert.deepEqual(models, ["google/gemini-4-hydrogen-free", "google/gemini-4-neon-free"]);
  assert.deepEqual(preview, ['root = TacticRecommendation("Incomplete', null, 'root = TacticRecommendation("Test")']);
});

