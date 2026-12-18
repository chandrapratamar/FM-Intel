import { ChatOpenAI } from "@langchain/openai";
import type { PublishAnalysis } from "./analysis-stream";

const freeFallback = "google/gemini-4-neon-free";

export async function streamTacticProgram(
  apiKey: string,
  modelId: string,
  system: string,
  evidence: unknown,
  requestSignal?: AbortSignal,
  publish?: PublishAnalysis,
) {
  const deadline = AbortSignal.timeout(105_000);
  const signal = requestSignal ? AbortSignal.any([requestSignal, deadline]) : deadline;
  const startedAt = performance.now();
  const input = JSON.stringify(evidence);
  const attempts = modelId === freeFallback ? [modelId] : [modelId, freeFallback];
  try {
    for (const id of attempts) {
      signal.throwIfAborted();
      if (id !== modelId) publish?.(null);
      const model = new ChatOpenAI({
        model: id,
        apiKey,
        streaming: true,
        modelKwargs: { reasoning_effort: "low" },
        maxTokens: 6_000,
        useResponsesApi: false,
        configuration: { baseURL: "https://api.thesys.dev/v1" },
        timeout: 105_000,
        maxRetries: 0,
      });
      let program = "";
      let textChunks = 0;
      let firstTextAt = 0;
      let lastTextAt = 0;
      let finishReason: string | undefined;
      let reasoningTokens: number | undefined;
      const stream = await model.stream([["system", system], ["human", input]], { signal });
      for await (const chunk of stream) {
        // Text chunks carry the OpenUI program. Reasoning and usage chunks carry no renderable text.
        program += chunk.text;
        if (chunk.text) {
          lastTextAt = performance.now();
          if (!textChunks) firstTextAt = lastTextAt;
          textChunks++;
          publish?.(chunk.text);
        }
        const finish = chunk.response_metadata.finish_reason;
        if (typeof finish === "string") finishReason = finish;
        reasoningTokens = chunk.usage_metadata?.output_token_details?.reasoning ?? reasoningTokens;
      }

      if (signal.aborted) throw signal.reason;
      if (finishReason === "content_filter") {
        throw new Error("The model stopped before returning a tactic.");
      }
      if (program.trim() && finishReason !== "length") {
        console.info("FM Intel received %d OpenUI text chunks spanning %d ms, after %d ms to first text, with %s.",
          textChunks, Math.round(lastTextAt - firstTextAt), Math.round(firstTextAt - startedAt), id);
        return { program: program.trim(), usedFallback: id !== modelId };
      }

      console.warn("FM Intel: unusable OpenUI stream from %s (finish=%s, reasoning=%s, output characters=%d).",
        id, finishReason ?? "unreported", reasoningTokens ?? "unreported", program.length);
    }
  } catch (error) {
    if (requestSignal?.aborted) throw new Error("The squad analysis was cancelled.");
    const message = error instanceof Error ? error.message : String(error);
    console.warn("FM Intel generation failed after %d ms: %s", Math.round(performance.now() - startedAt),
      error instanceof Error ? error.name : "Unknown error");
    if (deadline.aborted || /timed?\s*out|timeout/i.test(message)) {
      throw new Error("FM data loaded, but the OpenUI model timed out. Click Analyse Squad to retry.");
    }
    throw new Error("OpenUI Gateway could not generate the tactic. " + message);
  }

  throw new Error("Both OpenUI models finished without a complete tactic. Click Analyse Squad to retry.");
}

