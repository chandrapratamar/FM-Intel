"use client";

import { useEffect, useRef, useState } from "react";
import { Renderer } from "@openuidev/react-lang";
import type { Proposal } from "@/lib/fm-intel/tactic-model";
import type { Tactics } from "@/lib/fm-intel/snapshot";
import type { TacticMode } from "@/lib/fm-intel/tactic-contract";
import type { TacticOutcome, TacticReview, TacticReviewChange } from "@/lib/fm-intel/tactic-review";
import { tacticChangeCount } from "@/lib/fm-intel/tactic-review";
import { TacticDraftContent, tacticLibrary } from "./tactic-library";
import { TacticReceipt } from "./tactic-receipt";
import { AnalysisPreview } from "./analysis-preview";
import { ActionButton } from "./action-button";
import { requestAnalysis, type TacticPitchPreview } from "@/lib/fm-intel/analysis-stream";
import { PlayerFace } from "./player-face";
import { FormationPitch, PhaseSwitch, phaseLabels, type Phase } from "./formation-pitch";
import shared from "./builder.module.css";
import styles from "./tactic-builder.module.css";

export class RejectedRequest extends Error {}

export async function tacticRequest<T>(body: Record<string, unknown>, endpoint = "/api/fm-intel/tactics"): Promise<T> {
  const response = await fetch(endpoint, {
    method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify(body),
  });
  const result = await response.json();
  if (response.status >= 400 && response.status < 500) {
    throw new RejectedRequest(result.message ?? "FM Intel rejected the request.");
  }
  if (!response.ok) throw new Error(result.message ?? "FM Intel could not complete the request.");
  return result;
}

const modeLabels = { build: "Build from squad", improve: "Improve active tactic" };
type Player = Proposal["lineup"][number];

function PitchPlayer({ player, phase }: { player: Player; phase: Phase }) {
  return <>
    <span className={styles.playerMarker}>
      <PlayerFace id={player.playerId} name={player.name} />
      <small>{player[phase].position}</small>
    </span>
    <strong>{player.name}</strong><span className={styles.playerRole}>{player[phase].role}</span>
  </>;
}

function LineupList({ lineup, phase, selection }: {
  lineup: Player[]; phase: Phase; selection?: TacticReview["selection"];
}) {
  return <ul className={styles.lineupList}>
    {lineup.map((player) => <li key={player.playerId}>
      <div className={styles.lineupFace}><PlayerFace id={player.playerId} name={player.name} /></div>
      <span className={styles.lineupPosition}>{player[phase].position}</span>
      <strong>{player.name}</strong><small>{player[phase].role}</small>
      {selection?.incoming.includes(player.playerId) && <small className={styles.lineupChange}>Joins XI</small>}
      {selection?.[phase][player.playerId] && <small className={styles.lineupChange}>From {selection[phase][player.playerId]}</small>}
    </li>)}
  </ul>;
}

function PlannedChanges({ title, changes, active }: { title: string; changes: TacticReviewChange[]; active: boolean }) {
  return <section className={styles.changeGroup} aria-label={title}>
    <h4>{title}</h4>
    {changes.length ? <ul className={styles.changeList}>
      {changes.map((change, index) => <li key={index}>
        <div><strong>{change.label}</strong>{change.subject && <small>{change.subject}</small>}</div>
        <div className={styles.values}>
          <div><small>Current</small><span>{change.current ?? (active ? "Unavailable" : "Read when slot activates")}</span></div>
          <span aria-hidden="true">→</span>
          <div><small>Proposed</small><span>{change.proposed ?? "Planned in FM"}</span></div>
        </div>
      </li>)}
    </ul> : <p className={styles.muted}>No changes planned.</p>}
  </section>;
}

export function TacticBuilder({ ready, tactics, onTacticsRead }: {
  ready: boolean; tactics: Tactics | null; onTacticsRead: (snapshot: Tactics | null) => void;
}) {
  const [mode, setMode] = useState<TacticMode>("build");
  const [draft, setDraft] = useState<{ mode: TacticMode; proposal: Proposal } | null>(null);
  const [phase, setPhase] = useState<Phase>("ip");
  const [selected, setSelected] = useState<number | null>(null);
  const [name, setName] = useState("");
  const [slot, setSlot] = useState<number | null>(null);
  const [review, setReview] = useState<TacticReview | null>(null);
  const [outcome, setOutcome] = useState<(TacticOutcome & { slot: TacticReview["slot"] }) | null>(null);
  const [working, setWorking] = useState<"analyse" | "review" | "apply" | null>(null);
  const [previewProgram, setPreviewProgram] = useState("");
  const [previewPitch, setPreviewPitch] = useState<TacticPitchPreview>();
  const [error, setError] = useState("");
  const reviewHeading = useRef<HTMLHeadingElement>(null);
  const reviewAction = useRef<HTMLButtonElement>(null);
  const proposal = draft?.mode === mode ? draft.proposal : null;
  const detail = proposal?.lineup.find((player) => player.playerId === selected);
  const slots = tactics?.slots ?? outcome?.tactics?.slots ?? proposal?.slots ?? [];
  const target = slots.find((item) => item.slot === slot);
  const currentDestination = tactics?.slots.find((item) => item.slot === outcome?.slot.slot);
  const shape = phase === "ip" ? proposal?.formation.inPossession : proposal?.formation.outOfPossession;
  const plannedCount = review ? review.settings.length + review.lineup.length : 0;
  const hasChanges = !!review && (!review.slot.isActive || plannedCount > 0);

  useEffect(() => {
    if (review) reviewHeading.current?.focus();
  }, [review]);

  async function analyse() {
    setWorking("analyse");
    setPreviewProgram("");
    setPreviewPitch(undefined);
    setError("");
    try {
      const next = await requestAnalysis<Proposal>("/api/fm-intel/tactics", { action: "analyse", mode },
        setPreviewProgram, (progress) => {
          if (progress.tacticPreview) setPreviewPitch(progress.tacticPreview);
        });
      setOutcome(null);
      setDraft({ mode, proposal: next });
      setName(next.name);
      setSlot(next.slots.find((item) => item.isActive)?.slot ?? next.slots[0]?.slot ?? null);
      setSelected(null);
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : "Analysis failed.");
    } finally {
      setPreviewProgram("");
      setPreviewPitch(undefined);
      setWorking(null);
    }
  }

  async function prepareReview() {
    if (!proposal || outcome || !target || !ready || working || !name.trim()) return;
    setWorking("review");
    setError("");
    try {
      setReview(await tacticRequest<TacticReview>({ action: "review", draftId: proposal.id, slot: target.slot, name }));
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : "Review failed.");
    } finally {
      setWorking(null);
    }
  }

  async function apply() {
    if (!review || !hasChanges || !ready || working) return;
    setWorking("apply");
    setError("");
    try {
      const result = await tacticRequest<TacticOutcome>({ action: "apply", reviewId: review.id });
      setOutcome({ ...result, slot: review.slot });
      onTacticsRead(result.tactics);
    } catch (failure) {
      if (failure instanceof RejectedRequest) {
        setError(failure.message);
      } else {
        setOutcome({ status: "unverified", slot: review.slot, result: null, tactics: null,
          message: "FM did not return a confirmation. Check the tactic in FM before trying again." });
        onTacticsRead(null);
      }
    } finally {
      setReview(null);
      setWorking(null);
    }
  }

  function backToDraft() {
    setReview(null);
    requestAnimationFrame(() => reviewAction.current?.focus());
  }

  function playerCard(player: Player) {
    const position = player[phase];
    return <button type="button" key={player.playerId} className={styles.playerCard}
      aria-pressed={selected === player.playerId}
      aria-label={player.name + ", " + position.position + ", " + position.role}
      onClick={() => setSelected((value) => value === player.playerId ? null : player.playerId)}>
      <PitchPlayer player={player} phase={phase} />
    </button>;
  }

  const reviewPanel = review && proposal && (
    <section className={styles.review} aria-labelledby="tactic-review">
      <header className={styles.reviewHeader}>
        <div>
          <h3 ref={reviewHeading} tabIndex={-1} id="tactic-review">Review {tacticChangeCount(plannedCount)}</h3>
          <p className={styles.muted}>Draft · {review.name}</p>
        </div>
        <div className={styles.reviewTarget}>
          <span className={styles.muted}>Destination in FM</span>
          <strong>Slot {review.slot.slot} · {review.slot.name || "Unnamed tactic"}</strong>
          <small>{review.slot.isActive ? "Active tactic" : "Will become active"}</small>
        </div>
      </header>
      <section className={styles.formationChanges} aria-label="Proposed formations">
        {([
          [phaseLabels.ip, review.formations.inPossession],
          [phaseLabels.oop, review.formations.outOfPossession],
        ] as const).map(([label, values]) => <div key={label} className={styles.changeGroup}>
          <h4>{label}</h4>
          <div className={styles.values}>
            <div><small>Current</small><span>{values.current ?? "Read when slot activates"}</span></div>
            <span aria-hidden="true">→</span>
            <div><small>Proposed</small><span>{values.proposed}</span></div>
          </div>
        </div>)}
      </section>
      <div className={styles.reviewGrid}>
        <PlannedChanges title="Team settings" changes={review.settings.filter((change) => change.label !== "Formation")} active={review.slot.isActive} />
        <PlannedChanges title="Lineup and roles" changes={review.lineup} active={review.slot.isActive} />
      </div>
      {!review.slot.isActive && <p className={styles.muted}>FM checks this slot’s current settings and resolves the exact lineup changes after activation.</p>}
      {review.slot.isActive && review.result.steps.some((step) => step.action === "Lineup" && step.status === "Planned") &&
        <p className={styles.muted}>The lineup counts as one planned change. FM resolves individual moves after the formation changes.</p>}
      {proposal.style && review.result.steps.some((step) => step.action === "Style" && step.status === "Unchanged") &&
        <p className={styles.muted}>FM already reports {proposal.style}. It will keep team instructions outside this plan.</p>}
      {review.result.notes.length > 0 && <details className={styles.disclosure}>
        <summary>FM dry-run notes</summary>
        <ul>{review.result.notes.map((note, index) => <li key={index}>{note}</li>)}</ul>
      </details>}
      <footer className={styles.reviewActions}>
        <p>{hasChanges ? "The starting XI is shared across tactic slots. Check the bench after applying." : "FM reports that this slot already matches the draft."}</p>
        <div>
          <button type="button" onClick={backToDraft} disabled={!!working}>Back to draft</button>
          {hasChanges && <ActionButton className={styles.primary} label={plannedCount
            ? `Apply ${tacticChangeCount(plannedCount)} to Slot ${review.slot.slot}` : `Activate Slot ${review.slot.slot}`}
            onClick={apply} busy={working === "apply"} disabled={!ready || !!working} />}
        </div>
      </footer>
    </section>
  );

  return <section className={shared.builder} aria-labelledby="tactic-builder"
    data-analysis-running={working === "analyse" ? "" : undefined}>
    <header className={shared.header}>
      <h2 id="tactic-builder">Tactic Builder</h2>
      {!review && <div className={styles.modeBar}>
        <div className={styles.phase} role="group" aria-label="Tactic Builder mode">
          {(["build", "improve"] as const).map((key) => <button key={key} type="button"
            aria-pressed={mode === key} disabled={!!working} onClick={() => {
              setMode(key);
              setError("");
            }}>{modeLabels[key]}</button>)}
        </div>
        <ActionButton label="Analyse Squad" className={shared.analyseButton} onClick={analyse}
          busy={working === "analyse"} disabled={!ready || !!working} />
      </div>}
    </header>
    {!proposal && !working && <p className={shared.status}>{mode === "build"
      ? "Recommend both formations and a starting XI from your squad."
      : "Keep your active formations and refine the lineup, roles and instructions."}</p>}
    {working === "analyse" && previewProgram && <TacticDraftContent.Provider value={previewPitch ? {
      controls: null,
      pitch: <section className={styles.formationPanel} data-analysis-preview="squad-fit" aria-label={previewPitch.title}>
        <div className={styles.formationBar}>
          <PhaseSwitch phase={phase} change={setPhase} />
          <strong>{phase === "ip" ? previewPitch.formation.inPossession : previewPitch.formation.outOfPossession}</strong>
        </div>
        <FormationPitch players={previewPitch.lineup} positionOf={(player) => player[phase].position}
          renderPlayer={(player) => <div className={styles.playerCard}><PitchPlayer player={player} phase={phase} /></div>}
          label={previewPitch.title + " · " + phaseLabels[phase]} />
        <p className={styles.muted}>{previewPitch.title}</p>
      </section>,
    } : null}>
      <AnalysisPreview library={tacticLibrary} program={previewProgram} root="TacticRecommendation" />
    </TacticDraftContent.Provider>}
    {error && <p role="alert" className={shared.error}>{error}</p>}

    {proposal && (
      <TacticDraftContent.Provider value={{
        notice: proposal.notice,
        focusPanel: reviewPanel || (outcome && <TacticReceipt outcome={outcome} slot={outcome.slot} />),
        pitch: <section className={styles.formationPanel} aria-label={outcome?.status === "verified" ? "Applied formation" : "Proposed formation"}>
          <div className={styles.formationBar}>
            <PhaseSwitch phase={phase} change={setPhase} />
            <strong>{shape}</strong>
          </div>
          {outcome && outcome.status !== "verified" && <p className={styles.muted}>Draft preview</p>}
          <FormationPitch players={proposal.lineup} positionOf={(player) => player[phase].position}
            renderPlayer={playerCard} label={phaseLabels[phase] + " pitch"} />
          <details className={styles.disclosure}>
            <summary>{review ? "Proposed XI and roles" : "Starting XI and roles"}</summary>
            {review?.selection && review.selection.outgoing.length > 0 &&
              <p className={styles.muted}>Leaving the XI · {review.selection.outgoing.join(", ")}</p>}
            <LineupList lineup={proposal.lineup} phase={phase} selection={review?.selection} />
          </details>
        </section>,
        controls: !review && <>
          <section className={styles.sideCard} aria-labelledby="tactic-destination">
            <h3 id="tactic-destination">{outcome ? "FM slot" : "Destination"}</h3>
            {outcome ? <>
              <p>Slot {outcome.slot.slot} · {currentDestination?.name || outcome.slot.name || "Unnamed tactic"}</p>
              <p className={styles.muted}>{currentDestination?.isActive ? "Active in FM"
                : currentDestination ? "Inactive in FM" : "Active status unavailable"}</p>
            </> : <>
              <div className={styles.destinationFields}>
                <label htmlFor="tactic-slot">Tactic slot
                  <select id="tactic-slot" value={target?.slot ?? ""} disabled={!!working}
                    onChange={(event) => setSlot(Number(event.target.value))}>
                    {!target && <option value="" disabled>Choose a slot</option>}
                    {slots.map((item) => <option key={item.slot} value={item.slot}>
                      Slot {item.slot} · {item.name || "Unnamed tactic"}{item.isActive ? " (active)" : ""}
                    </option>)}
                  </select>
                </label>
                <label htmlFor="tactic-name"><span>Draft name <small>(local)</small></span>
                  <input id="tactic-name" maxLength={80} value={name} disabled={!!working}
                    onChange={(event) => setName(event.target.value)} />
                </label>
              </div>
              {target && !target.isActive && <p className={styles.muted}>This slot becomes active after applying.</p>}
              <ActionButton className={styles.primary} ref={reviewAction}
                label={target ? `Review changes for Slot ${target.slot}` : "Review changes"} onClick={prepareReview}
                busy={working === "review"} disabled={!ready || !!working || !name.trim() || !target} />
            </>}
          </section>

          <section className={styles.sideCard} aria-labelledby="tactic-team-settings">
            <h3 id="tactic-team-settings">Team settings</h3>
            {proposal.style && <p className={styles.mentality}><span>Base style</span><strong>{proposal.style}</strong></p>}
            <p className={styles.mentality}><span>Mentality</span><strong>{proposal.mentality}</strong></p>
            {proposal.instructions.length > 0 ? <details className={styles.disclosure}>
              <summary>{proposal.instructions.length} {outcome?.status === "verified" ? "" : "proposed "}team {proposal.instructions.length === 1 ? "instruction" : "instructions"}</summary>
              <dl className={styles.instructionList}>{proposal.instructions.map(({ name, value }) =>
                <div key={name}><dt>{name}</dt><dd>{value}</dd></div>)}</dl>
            </details> : <p className={styles.muted}>Keep current team instructions.</p>}
          </section>

          {detail && <section className={styles.sideCard} aria-label="Selected player role">
            <h3>{detail.name}</h3>
            <p>{detail[phase].position} · {detail[phase].role}</p>
            {detail[phase].rating && <p className={styles.muted}>Role fit {detail[phase].rating}</p>}
            {detail[phase].instructions.length > 0 && <ul className={styles.playerInstructions}>
              {detail[phase].instructions.map((instruction) => <li key={instruction}>{instruction}</li>)}
            </ul>}
          </section>}
        </>,
      }}>
        <Renderer library={tacticLibrary} response={proposal.program} />
      </TacticDraftContent.Provider>
    )}
  </section>;
}
