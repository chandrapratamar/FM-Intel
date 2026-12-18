import type { Proposal } from "./tactic-model";
import type { OpponentProposal, PredictedOpponentPlayer } from "./opponent-contract";
import type { RecruitmentSnapshot } from "./transfer-model";

export const analysisStreamType = "application/x-ndjson";
export type TacticPitchPreview = Pick<Proposal, "formation" | "lineup"> & { title: string };
export type OpponentLineupPreview = Pick<OpponentProposal, "predictedShape" | "predictedOutOfPossessionShape"> & {
  predictedLineup: PredictedOpponentPlayer[];
};
export type AnalysisProgress = {
  detail: string;
  facts?: { label: string; value: string }[];
  tacticPreview?: TacticPitchPreview;
  opponentPreview?: OpponentLineupPreview;
  recruitmentPreview?: RecruitmentSnapshot;
};
export type PublishAnalysis = (update: string | null | AnalysisProgress) => void;

type AnalysisEvent<T> =
  | { type: "program"; chunk: string }
  | { type: "reset" }
  | { type: "progress"; progress: AnalysisProgress }
  | { type: "complete"; result: T }
  | { type: "error"; message: string };

export function streamAnalysis<T>(request: Request,
  analyse: (signal: AbortSignal, publish: PublishAnalysis) => Promise<T>, fallbackMessage: string,
) {
  const cancelled = new AbortController();
  const signal = AbortSignal.any([request.signal, cancelled.signal]);
  const encoder = new TextEncoder();
  const traceId = crypto.randomUUID();

  return new Response(new ReadableStream({
    start(controller) {
      const send = (event: AnalysisEvent<T>) => {
        if (!signal.aborted) controller.enqueue(encoder.encode(JSON.stringify(event) + "\n"));
      };
      void analyse(signal, (update) => {
        if (update === null) send({ type: "reset" });
        else if (typeof update === "string") send({ type: "program", chunk: update });
        else send({ type: "progress", progress: update });
      })
        .then((result) => send({ type: "complete", result }))
        .catch((error) => {
          const message = error instanceof Error && error.name !== "ZodError" ? error.message : fallbackMessage;
          if (!signal.aborted) console.warn("FM Intel analysis failed: %s", message);
          send({ type: "error", message });
        })
        .finally(() => {
          if (!cancelled.signal.aborted) controller.close();
        });
    },
    cancel() {
      cancelled.abort();
    },
  }), { headers: { "Content-Type": analysisStreamType, "Cache-Control": "no-store, no-transform",
    "X-FM-Intel-Analysis": traceId } });
}

const previewRoots: Record<string, string> = {
  "/api/fm-intel/tactics": "TacticRecommendation",
  "/api/fm-intel/opponent": "OpponentRecommendation",
  "/api/fm-intel/transfer": "RecruitmentPlan",
};

// A second animation frame gives the committed preview a repaint opportunity before the final view replaces it.
function afterPreviewFrame(callback: () => void) {
  return new Promise<void>((resolve) => {
    let nextFrame = 0;
    const firstFrame = requestAnimationFrame(() => {
      nextFrame = requestAnimationFrame(() => {
        window.clearTimeout(deadline);
        callback();
        resolve();
      });
    });
    const deadline = window.setTimeout(() => {
      cancelAnimationFrame(firstFrame);
      cancelAnimationFrame(nextFrame);
      resolve();
    }, 140);
  });
}

export async function requestAnalysis<T>(
  endpoint: string, body: Record<string, unknown>, showProgram: (program: string) => void,
  showProgress?: (progress: AnalysisProgress) => void,
): Promise<T> {
  const response = await fetch(endpoint, {
    method: "POST",
    headers: { "Content-Type": "application/json", Accept: analysisStreamType },
    body: JSON.stringify(body),
  });
  if (!response.ok || !response.headers.get("Content-Type")?.includes(analysisStreamType)) {
    const result = await response.json();
    if (!response.ok) throw new Error(result.message ?? "FM Intel could not start the analysis.");
    return result as T;
  }
  if (!response.body) throw new Error("FM Intel returned an empty analysis stream.");

  const reader = response.body.pipeThrough(new TextDecoderStream()).getReader();
  const root = previewRoots[endpoint];
  const browser = typeof window !== "undefined" && typeof document !== "undefined";
  const webView = browser && Boolean((window as Window & { chrome?: { webview?: unknown } }).chrome?.webview);
  const traceId = response.headers.get("X-FM-Intel-Analysis");
  const started = performance.now();
  let chunks = 0;
  let reads = 0;
  let firstChunkMs = 0;
  let lastChunkMs = 0;
  let firstVisibleMs = 0;
  let firstTacticPreviewMs: number | undefined;
  let firstEvidencePreviewMs: number | undefined;
  let visibleUpdates = 0;
  let previousText = "";
  let sampling = false;
  let committedUpdates = 0;
  let committedText = "";
  let parsed = false;
  const findPreview = () => document.querySelector('[data-analysis-preview="' + root + '"]');
  const sampleEvidence = () => {
    const selector = root === "TacticRecommendation" ? "squad-fit" : root + "-evidence";
    const bounds = document.querySelector('[data-analysis-preview="' + selector + '"]')?.getBoundingClientRect();
    if (!bounds?.height || bounds.bottom <= 0 || bounds.top >= window.innerHeight) return;
    const elapsed = Math.round(performance.now() - started);
    if (root === "TacticRecommendation") firstTacticPreviewMs ??= elapsed;
    else firstEvidencePreviewMs ??= elapsed;
  };
  const observer = browser && root ? new MutationObserver(() => {
    const preview = findPreview();
    parsed ||= !!preview?.hasAttribute("data-preview-parsed");
    const text = preview?.textContent?.trim() ?? "";
    if (!text || text === committedText) return;
    committedText = text;
    committedUpdates++;
  }) : null;
  const samplePreview = () => {
    sampleEvidence();
    const preview = findPreview();
    const bounds = preview?.getBoundingClientRect();
    if (!bounds?.width || !bounds.height || bounds.bottom <= 0 || bounds.top >= window.innerHeight) return;
    const text = preview?.textContent?.trim() ?? "";
    if (!text || text === previousText) return;
    previousText = text;
    if (!visibleUpdates) firstVisibleMs = Math.round(performance.now() - started);
    visibleUpdates++;
  };
  let pending = "";
  let program = "";
  try {
    while (true) {
      const { value, done } = await reader.read();
      if (done) throw new Error("The analysis stream ended before FM Intel returned a validated result.");
      const lines = (pending + value).split("\n");
      pending = lines.pop() ?? "";
      let programRead = false;
      for (const line of lines) {
        if (!line) continue;
        const event: AnalysisEvent<T> = JSON.parse(line);
        switch (event.type) {
          case "program":
            lastChunkMs = Math.round(performance.now() - started);
            if (!chunks) {
              firstChunkMs = lastChunkMs;
              observer?.observe(document.body, { childList: true, subtree: true, characterData: true,
                attributes: true, attributeFilter: ["data-preview-parsed"] });
            }
            chunks++;
            programRead = true;
            program += event.chunk;
            showProgram(program);
            break;
          case "reset":
            program = "";
            showProgram(program);
            break;
          case "progress":
            showProgress?.(event.progress);
            if (browser && root && (event.progress.tacticPreview || event.progress.opponentPreview || event.progress.recruitmentPreview) &&
              document.visibilityState === "visible") {
              void afterPreviewFrame(sampleEvidence);
            }
            break;
          case "complete":
            if (browser && root && program && document.visibilityState === "visible") await afterPreviewFrame(samplePreview);
            if (programRead) reads++;
            return event.result;
          case "error":
            throw new Error(event.message);
        }
      }
      if (programRead) {
        reads++;
        if (browser && root && !sampling && document.visibilityState === "visible") {
          sampling = true;
          void afterPreviewFrame(samplePreview).finally(() => { sampling = false; });
        }
      }
    }
  } finally {
    observer?.disconnect();
    if (browser && root && traceId) {
      void fetch("/api/fm-intel/analysis-diagnostics", {
        method: "POST", headers: { "Content-Type": "application/json" }, keepalive: true,
        body: JSON.stringify({ traceId, root, webView, chunks, reads, firstChunkMs, lastChunkMs, firstVisibleMs, visibleUpdates,
          committedUpdates, parsed, documentVisible: document.visibilityState === "visible", firstTacticPreviewMs,
          firstEvidencePreviewMs }),
      }).catch(() => {});
    }
    await reader.cancel().catch(() => {});
    reader.releaseLock();
  }
}
