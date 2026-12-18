import { Fragment, type ReactNode } from "react";
import styles from "./tactic-builder.module.css";

export const phaseLabels = { ip: "In possession", oop: "Out of possession" };
export type Phase = keyof typeof phaseLabels;

export function PhaseSwitch({ phase, change }: { phase: Phase; change: (phase: Phase) => void }) {
  return <div className={styles.phase} role="group" aria-label="Formation phase">
    {(["ip", "oop"] as const).map((key) =>
      <button key={key} type="button" aria-pressed={phase === key} onClick={() => change(key)}>{phaseLabels[key]}</button>)}
  </div>;
}

const bands = [
  [null, "STL", "ST", "STR", null],
  ["AML", "AMCL", "AMC", "AMCR", "AMR"],
  ["ML", "MCL", "MC", "MCR", "MR"],
  ["WBL", "DML", "DM", "DMR", "WBR"],
  ["DL", "DCL", "DC", "DCR", "DR"],
  [null, null, "SW", null, null],
  [null, null, "GK", null, null],
];
const positions = new Set(bands.flat().filter((position) => position !== null));

export function FormationPitch<T>({ players, positionOf, renderPlayer, label, compact }: {
  players: T[]; positionOf: (player: T) => string | undefined; renderPlayer: (player: T) => ReactNode;
  label: string; compact?: boolean;
}) {
  const lineup = players.map((player, index) => ({ player, index, position: positionOf(player) }));
  const unplaced = lineup.filter(({ position }) => !position || !positions.has(position));

  return <>
    {unplaced.length < lineup.length && <div className={styles.pitch} data-compact={compact ? "" : undefined} role="group" aria-label={label}>
      <span className={styles.penaltyAreas} aria-hidden="true" />
      {bands.map((band, row) => {
        const cells = band.flatMap((position, column) => {
          if (!position) return [];
          const occupants = lineup.filter((entry) => entry.position === position);
          return occupants.length ? [<div key={position} className={styles.pitchSlot} style={{ gridColumn: column + 1 }}>
            {occupants.map(({ player, index }) => <Fragment key={index}>{renderPlayer(player)}</Fragment>)}
          </div>] : [];
        });
        return cells.length > 0 && <div key={row} className={styles.pitchRow}>{cells}</div>;
      })}
    </div>}
    {unplaced.length > 0 && <div className={styles.unplaced} role="group" aria-label="Positions unavailable">
      <small>Positions unavailable</small>
      <div className={styles.pitchRow}>
        {unplaced.map(({ player, index }) => <Fragment key={index}>{renderPlayer(player)}</Fragment>)}
      </div>
    </div>}
  </>;
}
