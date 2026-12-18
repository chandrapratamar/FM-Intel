import { createContext, useContext } from "react";
import type { ReactNode } from "react";
import { createLibrary, defineComponent } from "@openuidev/react-lang";
import { opponentDefinition, type OpponentAdjustment } from "@/lib/fm-intel/opponent-contract";
import { PlayerFace } from "./player-face";
import styles from "./opponent.module.css";

export const OpponentThreatPlayers = createContext<Record<number, string> | undefined>(undefined);
export const OpponentPreviewPitch = createContext<ReactNode>(null);
export const OpponentLeadAdjustment = createContext<{ adjustment: OpponentAdjustment; selection?: ReactNode } | undefined>(undefined);

function FindingText({ item, players }: {
  item: { claim: string; basis: string; playerId?: number }; players?: Record<number, string>;
}) {
  const id = item.playerId;
  const name = id === undefined ? undefined : players?.[id];
  return <div className={name ? styles.portraitThreat : undefined}>
    {id !== undefined && name && <PlayerFace id={id} name={name} />}
    <span><span className={styles.basis}>{item.basis}</span>{" "}{item.claim}</span>
  </div>;
}

const OpponentRecommendation = defineComponent({
  ...opponentDefinition,
  props: opponentDefinition.props.partial(),
  component: function Recommendation({ props }) {
    const players = useContext(OpponentThreatPlayers);
    const pitch = useContext(OpponentPreviewPitch);
    const response = useContext(OpponentLeadAdjustment);
    const lead = props.threats?.[0];
    const otherThreats = props.threats?.slice(1);
    return <><section className={styles.report}>
      <h3>Match briefing</h3>
      {lead?.claim && <section className={styles.priority} aria-label="Top threat">
        <div>
          <h4>Top threat</h4>
          <FindingText item={lead} players={players} />
        </div>
        {response && <div className={styles.priorityResponse}>
          <h4>Recommended response</h4>
          <strong>{response.adjustment.settingLabel}</strong>
          <p>{response.adjustment.currentLabel} → {response.adjustment.proposedLabel}</p>
          {response.selection}
          <p>{response.adjustment.reason}</p>
          <p><strong>Trade-off</strong> {response.adjustment.tradeOff}</p>
        </div>}
      </section>}
      {props.summary && <p>{props.summary}</p>}
      <div className={styles.findings}>
        {Array.isArray(props.threats) && ([
          ["Strengths", props.strengths], ["Weaknesses", props.weaknesses],
          [lead ? "Other threats" : "Threats", lead && !otherThreats?.length ? undefined : otherThreats],
        ] as const)
          .map(([heading, items]) => items && <div key={heading}>
            <h4>{heading}</h4>
            {items.length ? <ul>{items.map((item, index) => <li key={index}>
              <FindingText item={item} players={players} />
            </li>)}</ul> : <p>Insufficient evidence.</p>}
          </div>)}
      </div>
    </section>
    {props.summary?.trim() && Array.isArray(props.adjustments) && pitch}
    </>;
  },
});

export const opponentLibrary = createLibrary({ root: opponentDefinition.name, components: [OpponentRecommendation] });
