"use client";

import { createContext, useCallback, useContext, useEffect, useRef, useState } from "react";
import { createLibrary, defineComponent, Renderer } from "@openuidev/react-lang";
import { z } from "zod/v4";
import { fixtureIdentity, formatGameDate } from "@/lib/fm-intel/snapshot";
import type { Overview, Tactics } from "@/lib/fm-intel/snapshot";
import styles from "./workspace.module.css";
import { TacticBuilder } from "./tactic-builder";
import { OpponentAnalysis } from "./opponent-analysis";
import { TransferRoom } from "./transfer-room";
import { ClubCrest } from "./club-crest";
import { ActionButton } from "./action-button";
import { OpenUiSetup } from "./openui-setup";

type WorkspaceState = {
  overview: Overview | null;
  tactics: Tactics | null;
  tacticsError: string;
  loading: boolean;
  refresh: () => void;
  receiveTactics: (snapshot: Tactics | null) => void;
};
const WorkspaceData = createContext<WorkspaceState | null>(null);

function useWorkspace() {
  const data = useContext(WorkspaceData);
  if (!data) throw new Error("FM Intel workspace data is missing.");
  return data;
}

const connectionLabel = {
  ready: "Connected",
  processing: "FM processing",
  "no-save": "No save loaded",
  offline: "Disconnected",
};

const FixturePanel = defineComponent({
  name: "FixturePanel",
  description: "The next competitive fixture from Football Manager.",
  props: z.object({}),
  component: function FixtureView() {
    const { overview, loading } = useWorkspace();
    const match = overview?.fixture;

    return (
      <section className={styles.fixture} aria-labelledby="next-fixture">
        <h2 id="next-fixture" className={styles.eyebrow}>Next fixture</h2>
        {match ? (
          <>
            <p className={styles.opponent}><ClubCrest id={match.opponentClubId} name={match.opponent} size={24} />{match.opponent}</p>
            <p className={styles.matchMeta}>
              <time dateTime={match.date}>{formatGameDate(match.date)}</time>
              <span>{match.venue}</span>
              {match.competition && <span>{match.competition}</span>}
            </p>
          </>
        ) : (
          <p className={styles.message} role="status">
            {loading && !overview ? "Reading the schedule…" : overview?.fixtureError ??
              (overview?.status === "ready" ? "No upcoming competitive fixture." : "The schedule will appear when your save is ready.")}
          </p>
        )}
      </section>
    );
  },
});

const TacticSlots = defineComponent({
  name: "TacticSlots",
  description: "Occupied FM tactic slots and the current tactic.",
  props: z.object({}),
  component: function TacticSlotsView() {
    const { tactics, tacticsError, loading, overview } = useWorkspace();
    const [selectedSlot, setSelectedSlot] = useState<number | null>(null);
    const active = tactics?.slots.find((slot) => slot.isActive);
    const formation = tactics?.active.inPossessionFormation;
    const selected = tactics?.slots.find((slot) => slot.slot === selectedSlot) ?? active ?? tactics?.slots[0];

    return (
      <details className={styles.tactics}>
        <summary className={styles.tacticsSummary}>
          <span className={styles.eyebrow}>Active tactic</span>
          <strong>{active ? active.name || "Unnamed tactic" : loading ? "Reading tactics…" : "Unavailable"}</strong>
          <span className={styles.matchMeta}>
            {active && formation && <span>{formation}</span>}
            {active && <span>Slot {active.slot}</span>}
            <span className={styles.slotToggle}>Tactic slots</span>
          </span>
        </summary>
        <div className={styles.slotPanel}>
          {tacticsError && <p role="status" className={styles.message}>{tacticsError}</p>}
          {tactics?.slots.length ? <>
            <ul className={styles.slotList}>
              {tactics.slots.map((slot) => (
                <li key={slot.slot}>
                  <button type="button" className={styles.slot} data-active={slot.isActive}
                    aria-pressed={selected?.slot === slot.slot} onClick={() => setSelectedSlot(slot.slot)}>
                    <span className={styles.slotNumber}>{String(slot.slot).padStart(2, "0")}</span>
                    <span className={styles.slotName}>{slot.name || "Unnamed tactic"}</span>
                    {slot.isActive && <span className={styles.active}>Active</span>}
                  </button>
                </li>
              ))}
            </ul>
            {selected && (
              <div className={styles.details}>
                <h3>{selected.name || "Unnamed tactic"}</h3>
                <dl>
                  {selected.isActive && tactics.active.inPossessionFormation &&
                    <div><dt>In possession</dt><dd>{tactics.active.inPossessionFormation}</dd></div>}
                  {selected.isActive && tactics.active.outOfPossessionFormation &&
                    <div><dt>Out of possession</dt><dd>{tactics.active.outOfPossessionFormation}</dd></div>}
                  {selected.isActive && tactics.active.mentality &&
                    <div><dt>Mentality</dt><dd>{tactics.active.mentality}</dd></div>}
                  {selected.effectiveness?.overall &&
                    <div><dt>Effectiveness</dt><dd>{selected.effectiveness.overall}</dd></div>}
                </dl>
              </div>
            )}
          </> : !tacticsError && (
            <p className={styles.message} role="status">
              {loading ? "Reading your tactics…" : overview?.status === "ready"
                ? "No populated tactic slots." : "Saved tactics will appear when your save is ready."}
            </p>
          )}
        </div>
      </details>
    );
  },
});


const OverviewPanel = defineComponent({
  name: "FmIntelOverview",
  description: "The read-only FM Intel workspace.",
  props: z.object({ fixture: FixturePanel.ref, tactics: TacticSlots.ref }),
  component: function OverviewView({ props, renderNode }) {
    const { overview, tactics, loading, refresh, receiveTactics } = useWorkspace();
    const [feature, setFeature] = useState<"tactics" | "opponent" | "transfer">("tactics");
    const nextFixture = overview?.fixture ?? null;
    const opponentContext = JSON.stringify([overview?.club, nextFixture && fixtureIdentity(nextFixture)]);

    return (
      <main className={styles.workspace}>
        <header className={styles.header}>
          <div className={styles.identity}>
            <p className={styles.brand}>FM Intel</p>
            <h1>
              {overview?.club && <ClubCrest id={overview.clubId} name={overview.club} size={32} />}
              {overview?.club ?? "Football Manager"}
            </h1>
          </div>
          <div className={styles.controls}>
            {overview?.gameDate && <time className={styles.saveDate} dateTime={overview.gameDate}>{formatGameDate(overview.gameDate)}</time>}
            {!loading && <span className={styles.connection} data-ready={overview?.status === "ready"} role="status">
                {overview ? connectionLabel[overview.status] : "Connection interrupted"}
              </span>}
            <ActionButton label="Refresh" className={styles.refresh} busy={loading} disabled={loading} onClick={refresh} />
            <OpenUiSetup />
            <span className={styles.shortcut}><kbd>F7</kbd> Hide</span>
          </div>
        </header>
        {overview && overview.status !== "ready" && (
          <p className={styles.notice} role="status">
            {overview.status === "no-save" ? "Load a save in FM27, then refresh." :
              overview.status === "processing" ? "Wait for FM to finish processing, then refresh." :
              "Open FM27 with the MCP bridge running, then refresh."}
          </p>
        )}
        <div className={styles.grid}>
          {renderNode(props.fixture)}
          {renderNode(props.tactics)}
        </div>
        <nav className={styles.features} aria-label="FM Intel workspaces">
          <button type="button" aria-pressed={feature === "tactics"} onClick={() => setFeature("tactics")}>Tactic Builder</button>
          <button type="button" aria-pressed={feature === "opponent"} onClick={() => setFeature("opponent")}>Next Opponent</button>
          <button type="button" aria-pressed={feature === "transfer"} onClick={() => setFeature("transfer")}>Transfer Room</button>
        </nav>
        <div hidden={feature !== "tactics"}>
          <TacticBuilder ready={overview?.status === "ready"} tactics={tactics} onTacticsRead={receiveTactics} />
        </div>
        <div hidden={feature !== "opponent"}>
          <OpponentAnalysis key={opponentContext} ready={overview?.status === "ready"} fixture={nextFixture}
            tactics={tactics} onTacticsRead={receiveTactics} />
        </div>
        <div className={styles.transferPane} hidden={feature !== "transfer"}>
          <TransferRoom ready={overview?.status === "ready"} />
        </div>
      </main>
    );
  },
});

const library = createLibrary({
  root: "FmIntelOverview",
  components: [OverviewPanel, FixturePanel, TacticSlots],
});
const program = "root = FmIntelOverview(FixturePanel(), TacticSlots())";


export function FmIntelWorkspace() {
  const [overview, setOverview] = useState<Overview | null>(null);
  const [tactics, setTactics] = useState<Tactics | null>(null);
  const [tacticsError, setTacticsError] = useState("");
  const [loading, setLoading] = useState(true);
  const [revision, setRevision] = useState(0);
  const pendingRead = useRef<AbortController | null>(null);

  useEffect(() => {
    const controller = new AbortController();
    pendingRead.current = controller;
    const options = { signal: controller.signal, cache: "no-store" } as const;

    async function load() {
      try {
        const response = await fetch("/api/fm-intel?section=overview", options);
        const snapshot: Overview = await response.json();
        if (controller.signal.aborted) return;
        setOverview(snapshot);
        if (snapshot.club) {
          setTactics((current) => current?.teamName === snapshot.club ? current : null);
        }

        // Let the fixture reach the renderer while the more expensive tactics read runs.
        if (snapshot.status !== "ready") {
          if (snapshot.status === "no-save") setTactics(null);
          return;
        }

        const tacticResponse = await fetch("/api/fm-intel?section=tactics", options);
        const result = await tacticResponse.json();
        if (controller.signal.aborted) return;
        if (!tacticResponse.ok) {
          setTacticsError(result.message ?? "Tactics are unavailable.");
          return;
        }

        setTactics(result.teamName === snapshot.club ? result : null);
        setTacticsError(result.teamName === snapshot.club ? "" : "The active save changed. Refresh to read its tactics.");
      } catch {
        if (!controller.signal.aborted) setTacticsError("The FM Intel connection was interrupted. Refresh to try again.");
      } finally {
        if (!controller.signal.aborted) setLoading(false);
      }
    }

    void load();
    return () => controller.abort();
  }, [revision]);

  const refresh = useCallback(() => {
    pendingRead.current?.abort();
    setLoading(true);
    setTacticsError("");
    setRevision((value) => value + 1);
  }, []);

  useEffect(() => {
    const webview = (window as Window & { chrome?: { webview?: EventTarget } }).chrome?.webview;
    function onMessage(event: Event) {
      if ((event as MessageEvent<unknown>).data === "fm-intel-opened") {
        refresh();
      }
    }

    webview?.addEventListener("message", onMessage);
    return () => webview?.removeEventListener("message", onMessage);
  }, [refresh]);

  function receiveTactics(snapshot: Tactics | null) {
    if (!snapshot || snapshot.teamName !== overview?.club) {
      setTactics(null);
      refresh();
      return;
    }
    pendingRead.current?.abort();
    setTactics(snapshot);
    setTacticsError("");
    setLoading(false);
  }

  return (
    <WorkspaceData.Provider value={{ overview, tactics, tacticsError, loading, refresh, receiveTactics }}>
      <Renderer response={program} library={library} />
    </WorkspaceData.Provider>
  );
}
