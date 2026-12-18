"use client";

import { useRef } from "react";
import { autoClose } from "@openuidev/lang-core";
import { Renderer, type Library } from "@openuidev/react-lang";
import { normalizeTacticProgram } from "@/lib/fm-intel/tactic-contract";
import styles from "./builder.module.css";

export function AnalysisPreview({ library, program, root }: { library: Library; program: string; root: string }) {
  const panel = useRef<HTMLDivElement>(null);
  const response = autoClose(normalizeTacticProgram(program, root, true)).text;
  if (!response) return null;

  return <div ref={panel} className={styles.analysisPreview} data-analysis-preview={root} aria-label="Analysis preview">
    <Renderer library={library} response={response} isStreaming onParseResult={(result) => {
      if (panel.current && result?.root) panel.current.dataset.previewParsed = "";
    }} />
  </div>;
}
