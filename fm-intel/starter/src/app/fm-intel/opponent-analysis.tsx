"use client";

import { useEffect, useRef, useState } from "react";
import { Renderer } from "@openuidev/react-lang";
import { fixtureIdentity, formatGameDate } from "@/lib/fm-intel/snapshot";
import type { Fixture, Tactics } from "@/lib/fm-intel/snapshot";
import type { OpponentAdjustment, OpponentProposal, OpponentReview, PredictedOpponentPlayer } from "@/lib/fm-intel/opponent-contract";
import { opponentLibrary, OpponentLeadAdjustment, OpponentPreviewPitch, OpponentThreatPlayers } from "./opponent-library";
import { ClubCrest } from "./club-crest";
import { PlayerFace } from "./player-face";
import { FormationPitch, PhaseSwitch, phaseLabels, type Phase } from "./formation-pitch";
import type { TacticOutcome } from "@/lib/fm-intel/tactic-review";
import { tacticChangeCount } from "@/lib/fm-intel/tactic-review";
import { RejectedRequest, tacticRequest } from "./tactic-builder";
import { TacticReceipt } from "./tactic-receipt";
import { AnalysisPreview } from "./analysis-preview";
import { ActionButton } from "./action-button";
import { requestAnalysis, type OpponentLineupPreview } from "@/lib/fm-intel/analysis-stream";
import shared from "./builder.module.css";
import styles from "./opponent.module.css";
import pitchStyles from "./tactic-builder.module.css";

const opponentEndpoint = "/api/fm-intel/opponent";

function ChangeValues({ change }: { change: OpponentAdjustment }) {
  return <div className={styles.values}>
    <div><small>Current</small><span>{change.currentLabel}</span></div>
    <span className={styles.arrow} aria-hidden="true">→</span>
    <div><small>Proposed</small><span>{change.proposedLabel}</span></div>
  </div>;
}

function Rationale({ change }: { change: OpponentAdjustment }) {
  return <div className={styles.rationale}>
    <p>{change.reason}</p>
    <p><strong>Trade-off</strong> {change.tradeOff}</p>
  </div>;
}

function PredictedLineup({ players, shape, outOfPossessionShape, phase, setPhase }: {
  players?: PredictedOpponentPlayer[]; shape?: string; outOfPossessionShape?: string;
  phase: Phase; setPhase: (phase: Phase) => void;
}) {
  const outOfPossession = phase === "oop";
  const currentShape = outOfPossession ? outOfPossessionShape : shape;
  const positionOf = (player: PredictedOpponentPlayer) => outOfPossession ? player.outOfPossessionPosition : player.position;

  return <section className={styles.report} aria-labelledby="predicted-opponent-lineup">
    <header className={styles.lineupHeader}>
      <h3 id="predicted-opponent-lineup">Predicted opponent XI</h3>
      {currentShape && <span className={styles.muted}>{currentShape}</span>}
      {!!players?.length && <PhaseSwitch phase={phase} change={setPhase} />}
    </header>
    {players?.length ? <FormationPitch compact players={players} label={"Predicted opponent pitch · " + phaseLabels[phase]}
      positionOf={positionOf}
      renderPlayer={(player) => {
        const position = positionOf(player);
        const role = outOfPossession ? player.outOfPossessionRole : player.role;
        return <div className={pitchStyles.playerCard}>
          <div className={pitchStyles.playerMarker}>
            <PlayerFace id={player.playerId} name={player.name} />
            {position && <small>{position}</small>}
          </div>
          <strong>{player.name}</strong>
          <span className={pitchStyles.playerRole}>{role || "Role unavailable"}</span>
        </div>;
      }} /> : <p className={styles.muted}>FM has no lineup prediction for this briefing.</p>}
  </section>;
}

export function OpponentAnalysis({ ready, fixture, tactics, onTacticsRead }: {
  ready: boolean; fixture: Fixture | null; tactics: Tactics | null; onTacticsRead: (snapshot: Tactics | null) => void;
}) {
  const [draft, setDraft] = useState<OpponentProposal | null>(null);
  const [selected, setSelected] = useState<string[]>([]);
  const [name, setName] = useState("");
  const [slot, setSlot] = useState<number | null>(null);
  const [review, setReview] = useState<OpponentReview | null>(null);
  const [outcome, setOutcome] = useState<(TacticOutcome & Pick<OpponentReview, "slot" | "changes">) | null>(null);
  const [busy, setBusy] = useState<"analyse" | "review" | "apply" | null>(null);
  const [previewProgram, setPreviewProgram] = useState("");
  const [previewLineup, setPreviewLineup] = useState<OpponentLineupPreview>();
  const [lineupPhase, setLineupPhase] = useState<Phase>("ip");
  const [error, setError] = useState("");
  const slots = tactics?.slots ?? draft?.slots ?? [];
  const target = slots.find((item) => item.slot === slot);
  const reviewHeading = useRef<HTMLHeadingElement>(null);
  const reviewAction = useRef<HTMLButtonElement>(null);
  const canReview = ready && !busy && !outcome && !!target?.isActive && !!name.trim() && selected.length > 0;
  const confirmedSlotActive = review && slots.some((item) => item.slot === review.slot.slot && item.isActive);
  const leadAdjustment = draft?.adjustments.find((item) => item.key === draft.leadAdjustmentKey);
  const otherAdjustments = draft?.adjustments.filter((item) => item.key !== leadAdjustment?.key) ?? [];

  function selectAdjustment(key: string, checked: boolean) {
    setSelected((keys) => checked ? [...keys, key] : keys.filter((selectedKey) => selectedKey !== key));
  }

  useEffect(() => {
    if (review) reviewHeading.current?.focus();
  }, [review]);

  async function analyse() {
    if (!fixture || !ready || busy) return;
    setBusy("analyse");
    setPreviewProgram("");
    setPreviewLineup(undefined);
    setLineupPhase("ip");
    setError("");
    setReview(null);
    try {
      const result = await requestAnalysis<OpponentProposal>(opponentEndpoint, { action: "analyse" },
        setPreviewProgram, (progress) => {
          if (progress.opponentPreview) setPreviewLineup(progress.opponentPreview);
        });
      if (fixtureIdentity(result.fixture) !== fixtureIdentity(fixture)) {
        throw new Error("The next fixture changed during analysis. Refresh the fixture and try again.");
      }
      setOutcome(null);
      setDraft(result);
      setName(result.name);
      setSelected([]);
      setSlot(result.slots.find((item) => item.isActive)?.slot ?? result.slots[0]?.slot ?? null);
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : "The analysis failed.");
    } finally {
      setPreviewProgram("");
      setPreviewLineup(undefined);
      setBusy(null);
    }
  }

  async function prepare() {
    if (!draft || !canReview || !target) return;
    setBusy("review");
    setError("");
    try {
      setReview(await tacticRequest<OpponentReview>({
        action: "review", draftId: draft.id, keys: selected, slot: target.slot, name,
      }, opponentEndpoint));
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : "The dry run failed.");
    } finally {
      setBusy(null);
    }
  }

  async function apply() {
    if (!review || !ready || busy || !confirmedSlotActive) return;
    setBusy("apply");
    setError("");
    try {
      const result = await tacticRequest<TacticOutcome>({ action: "apply", reviewId: review.id }, opponentEndpoint);
      setOutcome({ ...result, slot: review.slot, changes: review.changes });
      onTacticsRead(result.tactics);
    } catch (failure) {
      if (failure instanceof RejectedRequest) {
        setError(failure.message);
      } else {
        setOutcome({ status: "unverified", slot: review.slot, changes: review.changes, result: null, tactics: null,
          message: "FM did not return a confirmation. Check the tactic in FM before trying again." });
        onTacticsRead(null);
      }
    } finally {
      setReview(null);
      setBusy(null);
    }
  }

  function backToAdjustments() {
    setReview(null);
    requestAnimationFrame(() => reviewAction.current?.focus());
  }

  return <section className={shared.builder} aria-labelledby="opponent-analysis"
    data-analysis-running={busy === "analyse" ? "" : undefined}>
    <header className={shared.header}>
      <h2 id="opponent-analysis">Next Opponent</h2>
      {!review && <ActionButton label="Analyse Next Opponent" className={shared.analyseButton} busy={busy === "analyse"}
        disabled={!ready || !fixture || !!busy} onClick={analyse} />}
    </header>
    {!fixture && !busy && <p className={shared.status}>No upcoming competitive fixture.</p>}
    {fixture && !draft && !busy && <p className={shared.status}>
      Analyse the opposition and review adjustments to your tactic.
    </p>}
    {fixture && <dl className={styles.fixture} data-analysis-context>
      <div><dt>Opponent</dt><dd className={styles.fixtureOpponent}>
        <ClubCrest id={fixture.opponentClubId} name={fixture.opponent} size={21} />{fixture.opponent}
      </dd></div>
      <div><dt>Match date</dt><dd><time dateTime={fixture.date}>{formatGameDate(fixture.date)}</time></dd></div>
      <div><dt>Competition</dt><dd>{fixture.competition || "Unavailable"}</dd></div>
      <div><dt>Venue</dt><dd>{fixture.venue}</dd></div>
    </dl>}
    {busy === "analyse" && previewProgram && <OpponentPreviewPitch.Provider value={previewLineup ? (
      <div className={styles.earlyLineup} data-analysis-preview="OpponentRecommendation-evidence">
        <PredictedLineup players={previewLineup.predictedLineup} shape={previewLineup.predictedShape}
          outOfPossessionShape={previewLineup.predictedOutOfPossessionShape} phase={lineupPhase} setPhase={setLineupPhase} />
      </div>
    ) : null}>
      <AnalysisPreview library={opponentLibrary} program={previewProgram} root="OpponentRecommendation" />
    </OpponentPreviewPitch.Provider>}
    {error && <p className={shared.error} role="alert">{error}</p>}

    {draft && <div className={styles.draftColumns}>
      <div className={styles.briefing}>
        <OpponentThreatPlayers.Provider value={draft.threatPlayers}>
          <OpponentLeadAdjustment.Provider value={leadAdjustment ? {
            adjustment: leadAdjustment,
            selection: !review && !outcome && <label className={styles.prioritySelect}>
              <input type="checkbox" checked={selected.includes(leadAdjustment.key)} disabled={!ready || !!busy}
                aria-label={`Include ${leadAdjustment.settingLabel}`}
                onChange={(event) => selectAdjustment(leadAdjustment.key, event.target.checked)} />
              Include
            </label>,
          } : undefined}>
            <Renderer library={opponentLibrary} response={draft.program} />
          </OpponentLeadAdjustment.Provider>
        </OpponentThreatPlayers.Provider>
        <PredictedLineup key={draft.id} players={draft.predictedLineup} shape={draft.predictedShape}
          outOfPossessionShape={draft.predictedOutOfPossessionShape} phase={lineupPhase} setPhase={setLineupPhase} />
        {(draft.likelyStyle || draft.warnings.length > 0) && (
          <aside className={styles.briefMeta} aria-label="Briefing context">
            <dl>
              {draft.likelyStyle && <div><dt>Manager style preset</dt><dd>{draft.likelyStyle}</dd></div>}
            </dl>
            {draft.warnings.length > 0 && <details className={styles.disclosure}>
              <summary>Source notes</summary>
              <ul>{draft.warnings.map((warning) => <li key={warning}>{warning}</li>)}</ul>
            </details>}
          </aside>
        )}
      </div>

      {!review && outcome && <TacticReceipt outcome={outcome} slot={outcome.slot} adjustments={outcome.changes} />}

      {review && <section className={styles.review} aria-labelledby="opponent-review">
        <header className={styles.reviewHeader}>
          <div>
            <h3 id="opponent-review" ref={reviewHeading} tabIndex={-1}>Review {tacticChangeCount(review.changes.length)}</h3>
            <p className={styles.muted}>Draft · {review.name}</p>
          </div>
          <div className={styles.reviewTarget}>
            <span className={styles.muted}>Destination in FM</span>
            <strong>Slot {review.slot.slot} · {review.slot.name || "Unnamed tactic"}</strong>
            <span className={styles.targetStatus} data-active={!!confirmedSlotActive}>
              {confirmedSlotActive ? "Active tactic" : "Slot no longer active"}
            </span>
          </div>
        </header>
        <ul className={styles.cards}>
          {review.changes.map((change) => <li className={styles.reviewChange} key={change.key}>
            <h4>{change.settingLabel}</h4>
            <ChangeValues change={change} />
          </li>)}
        </ul>
        {review.result.notes.map((note) => <p className={styles.muted} key={note}>{note}</p>)}
        <footer className={styles.reviewActions}>
          <p>{confirmedSlotActive ? "Dry run passed. Confirm to update this slot in FM." : "Activate this slot in FM, refresh, then review again."}</p>
          <div>
            <button type="button" disabled={!!busy} onClick={backToAdjustments}>Back to adjustments</button>
            <ActionButton className={styles.primary} label={`Apply ${tacticChangeCount(review.changes.length)} to Slot ${review.slot.slot}`}
              busy={busy === "apply"} disabled={!ready || !!busy || !confirmedSlotActive} onClick={apply} />
          </div>
        </footer>
      </section>}

      {!review && !outcome && <div className={styles.actionGrid}>
        {(otherAdjustments.length > 0 || !leadAdjustment) && <fieldset className={styles.adjustments} disabled={!ready || !!busy}>
          <legend>{leadAdjustment ? "Other adjustments" : "Recommended adjustments"}</legend>
          {otherAdjustments.length ? <div className={styles.cards}>
            {otherAdjustments.map((change, index) => {
              const id = "opponent-adjustment-" + index;
              return <article className={styles.adjustment} key={change.key}>
                <label htmlFor={id}>
                  <strong>{change.settingLabel}</strong>
                  <input id={id} type="checkbox" aria-describedby={id + "-detail"} checked={selected.includes(change.key)}
                    onChange={(event) => selectAdjustment(change.key, event.target.checked)} />
                </label>
                <div id={id + "-detail"}>
                  <ChangeValues change={change} />
                  <Rationale change={change} />
                </div>
              </article>;
            })}
          </div> : <p className={styles.muted}>No team-instruction changes suggested for this fixture.</p>}
        </fieldset>}

        <section className={styles.destination} aria-labelledby="opponent-destination">
          <header className={styles.destinationHeader}>
            <h3 id="opponent-destination">Destination</h3>
            <div className={styles.destinationActions}>
              <p role="status">{selected.length} of {draft.adjustments.length} selected</p>
              <ActionButton ref={reviewAction} className={styles.primary} label={target
                ? `Review ${selected.length ? tacticChangeCount(selected.length) : "changes"} for Slot ${target.slot}`
                : "Review changes"}
                busy={busy === "review"} disabled={!canReview} onClick={prepare} />
            </div>
          </header>
          <div className={styles.destinationFields}>
            <label htmlFor="opponent-slot">Tactic slot
              <select id="opponent-slot" value={target?.slot ?? ""} disabled={!!busy} onChange={(event) => setSlot(Number(event.target.value))}>
                {!target && <option value="" disabled>Choose a slot</option>}
                {slots.map((item) => <option value={item.slot} key={item.slot}>
                  Slot {item.slot} · {item.name || "Unnamed tactic"}{item.isActive ? " (active)" : ""}
                </option>)}
              </select>
            </label>
            <label htmlFor="opponent-draft-name">Draft name (local)
              <input id="opponent-draft-name" value={name} maxLength={80} disabled={!!busy} onChange={(event) => setName(event.target.value)} />
            </label>
          </div>
          {target && !target.isActive && <p className={styles.muted}>Activate this slot in FM and refresh to review it.</p>}
        </section>
      </div>}
    </div>}
  </section>;
}
