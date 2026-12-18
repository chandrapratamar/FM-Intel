import { createContext, useContext } from "react";
import type { ReactNode } from "react";
import { createLibrary, defineComponent, useIsStreaming } from "@openuidev/react-lang";
import { tacticDefinition } from "@/lib/fm-intel/tactic-contract";
import styles from "./tactic-builder.module.css";

export const TacticDraftContent = createContext<{
  pitch: ReactNode; controls: ReactNode; focusPanel?: ReactNode; notice?: string;
} | null>(null);

const TacticRecommendation = defineComponent({
  ...tacticDefinition,
  props: tacticDefinition.props.partial(),
  component: function Recommendation({ props }) {
    const draft = useContext(TacticDraftContent);
    const streaming = useIsStreaming();
    const showPitch = draft && (!streaming || (props.rationale?.trim() && Array.isArray(props.strengths)));
    const evidence = (props.strengths?.length || props.risks?.length) ? (
      <section className={styles.evidence} aria-label="Squad strengths and trade-offs">
        {!!props.strengths?.length && <div>
          <h4>Squad strengths</h4>
          <ul>{props.strengths.map((item, index) => <li key={index}>{item}</li>)}</ul>
        </div>}
        {!!props.risks?.length && <div>
          <h4>Trade-offs</h4>
          <ul>{props.risks.map((item, index) => <li key={index}>{item}</li>)}</ul>
        </div>}
      </section>
    ) : null;
    return <>
      {(props.name || props.rationale) && <section className={styles.recommendation}>
        {props.name && <h3>{props.name}</h3>}
        {props.rationale && <p>{props.rationale}</p>}
      </section>}
      {draft?.notice && <p className={styles.notice} role="status">{draft.notice}</p>}
      {showPitch ? <div className={styles.draftGrid} data-focus-panel={draft.focusPanel ? "" : undefined}>
        {draft.pitch}
        <div className={styles.sidebar}>
          {draft.focusPanel && <div className={styles.focusPanel}>{draft.focusPanel}</div>}
          {evidence}
          {draft.controls}
        </div>
      </div> : evidence}
    </>;
  },
});

export const tacticLibrary = createLibrary({ root: "TacticRecommendation", components: [TacticRecommendation] });
