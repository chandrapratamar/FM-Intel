"use client";

import { useState } from "react";
import type { ReactNode, Ref } from "react";
import { attributeFit } from "@/lib/fm-intel/transfer-contract";
import type { Profile } from "@/lib/fm-intel/transfer-contract";
import type { Candidate, SearchView } from "@/lib/fm-intel/transfer-model";
import { ActionButton } from "./action-button";
import { ClubCrest } from "./club-crest";
import { PlayerFace } from "./player-face";
import { CurrentFilters, readable } from "./transfer-filters";
import styles from "./transfer.module.css";

function knownAttributes(player: Candidate) {
  return Object.assign({}, ...Object.values(player.attributes ?? {})) as Record<string, string | null | undefined>;
}

function fitLabel(fit: ReturnType<typeof attributeFit>) {
  if (fit.low === null || fit.high === null) return "Unknown";
  const low = fit.low.toFixed(1);
  const high = fit.high.toFixed(1);
  return low === high ? low : low + "–" + high;
}

type RatedPlayer = { player: Candidate; fit: ReturnType<typeof attributeFit>; attributes: ReturnType<typeof knownAttributes> };

function coverage({ count, total }: RatedPlayer["fit"]) {
  return count + "/" + total + " attributes known";
}

export function PlayerClub({ player }: { player?: Pick<Candidate, "club" | "clubId"> }) {
  if (!player?.club) return null;
  return <span className={styles.playerClub} title={player.club}>
    <ClubCrest id={player.clubId} name={player.club} size={16} />
    <span>{player.club}</span>
  </span>;
}

function ComparePlayers({ players, profile, remove, busy }: {
  players: RatedPlayer[]; profile?: Profile; remove: (id: number) => void; busy: boolean;
}) {
  function row(label: string, render: (player: RatedPlayer) => ReactNode) {
    return <tr key={label}><th scope="row">{label}</th>
      {players.map((player) => <td key={player.player.id}>{render(player)}</td>)}</tr>;
  }

  return <div className={styles.tableScroll} role="region" aria-label="Scrollable player comparison" tabIndex={0}>
    <table className={styles.compareTable} aria-label="Player comparison">
      <thead><tr><th scope="col">Compare</th>{players.map(({ player }) => (
        <th scope="col" key={player.id}>
          <div className={styles.playerIdentity}>
            <PlayerFace id={player.id} name={player.name} />
            <strong>{player.name}</strong>
          </div>
          <button type="button" disabled={busy} aria-label={"Remove " + player.name + " from comparison"}
            onClick={() => remove(player.id)}>Remove</button>
        </th>
      ))}</tr></thead>
      <tbody>
        {row("Age · Club", ({ player }) => (
          <div className={styles.playerMeta}>
            {player.age != null && <span>{player.age}</span>}
            <PlayerClub player={player} />
            {player.age == null && !player.club && "Unknown"}
          </div>
        ))}
        {row("Position", ({ player }) => player.positions || player.bestPosition || "Unknown")}
        {row("Quoted value", ({ player }) => player.value || "Unknown")}
        {row("Quoted wage", ({ player }) => player.wage || "Unknown")}
        {row("Attribute fit", ({ fit }) => <>{fitLabel(fit)}<small>{coverage(fit)}</small></>)}
        {profile?.keyAttributes.map((attribute) => row(readable(attribute), ({ attributes }) => attributes[attribute] || "Unknown"))}
        {row("In-possession role", ({ player }) => player.bestRole || "Unknown")}
        {row("Out-of-possession role", ({ player }) => player.bestOutOfPossessionRole || "Unknown")}
        {row("Scouting", ({ player }) => <>{player.gradeLabel || "Grade unknown"}<small>{player.knowledge || "Knowledge unknown"}</small></>)}
      </tbody>
    </table>
  </div>;
}

export function TransferResults({ view, profile, selected, changeSelection, edit, shortlist, ready, busy, openingShortlist, heading }: {
  view: SearchView; profile?: Profile; selected: number[]; changeSelection: (ids: number[]) => void;
  edit: () => void; shortlist: () => void; ready: boolean; busy: boolean; openingShortlist: boolean; heading: Ref<HTMLHeadingElement>;
}) {
  const [sort, setSort] = useState("game");
  const [comparing, setComparing] = useState(false);
  const rated = view.candidates.players.map((player) => {
    const attributes = knownAttributes(player);
    return { player, attributes, fit: attributeFit(attributes, profile?.keyAttributes ?? []) };
  });
  const rows = sort === "age" ? rated.toSorted((a, b) => (a.player.age ?? 99) - (b.player.age ?? 99))
    : sort === "fit" ? rated.toSorted((a, b) => b.fit.count - a.fit.count || (b.fit.low ?? 0) - (a.fit.low ?? 0))
      : rated;
  const byId = new Map(rated.map((entry) => [entry.player.id, entry]));
  const comparison = selected.flatMap((id) => {
    const player = byId.get(id);
    return player ? [player] : [];
  });
  const showComparison = comparing && comparison.length > 0;

  function remove(id: number) {
    if (selected.length === 1) setComparing(false);
    changeSelection(selected.filter((current) => current !== id));
  }

  return <section className={styles.results} aria-labelledby="transfer-results">
    <header className={styles.sectionHeader}>
      <div>
        <h3 id="transfer-results" ref={heading} tabIndex={-1}>Player results</h3>
        <p className={styles.muted}>{profile?.role && profile.role + " · "}
          {rated.length} shown{view.candidates.total != null ? " of " + view.candidates.total.toLocaleString() : ""}</p>
      </div>
      <div className={styles.toolbar}>
        <button type="button" onClick={edit} disabled={busy}>Edit filters</button>
        <ActionButton className={styles.primary} label={"Shortlist selected" + (selected.length ? " (" + selected.length + ")" : "")}
          busy={openingShortlist} disabled={!ready || busy || !selected.length} onClick={shortlist} />
      </div>
    </header>

    <div className={styles.resultTools}>
      <div className={styles.segment} role="group" aria-label="Results view">
        <button type="button" aria-pressed={!showComparison} onClick={() => setComparing(false)}>Players</button>
        <button type="button" aria-pressed={showComparison} disabled={!selected.length} onClick={() => setComparing(true)}>
          Compare ({selected.length}/3)
        </button>
      </div>
      {rows.length > 0 && !showComparison && <label className={styles.sort}><span>Sort by</span>
        <select value={sort} onChange={(event) => setSort(event.target.value)}>
          <option value="game">FM order</option>
          <option value="age">Youngest</option>
          <option value="fit">Attribute coverage, then fit</option>
        </select>
      </label>}
      <details className={styles.activeFilters}>
        <summary>Filters active in FM</summary>
        <CurrentFilters filters={view.activeFilters} />
      </details>
    </div>

    <div hidden={showComparison} className={styles.resultSurface}>
      {rows.length === 0 ? <p className={styles.muted}>No players matched the selected filters.</p> :
        <div className={styles.tableScroll} role="region" aria-label="Scrollable player results" tabIndex={0}>
          <table className={styles.playerTable} aria-label="Search results">
            <thead><tr>
              <th scope="col"><span className={styles.visuallyHidden}>Select</span></th>
              <th scope="col">Player</th><th scope="col">Role and scouting</th>
              <th scope="col">Attribute fit</th><th scope="col">Quoted value</th><th scope="col">Quoted wage</th>
            </tr></thead>
            <tbody>{rows.map(({ player, fit }) => {
              const checked = selected.includes(player.id);
              return <tr key={player.id} data-selected={checked}>
                <td><input type="checkbox" aria-label={"Select " + player.name} checked={checked}
                  disabled={busy || (selected.length >= 3 && !checked)} onChange={() => checked
                    ? remove(player.id) : changeSelection([...selected, player.id])} /></td>
                <th scope="row">
                  <div className={styles.playerIdentity}>
                    <PlayerFace id={player.id} name={player.name} />
                    <div className={styles.playerDetails}>
                      <strong>{player.name}</strong>
                      <small className={styles.playerMeta}>
                        <PlayerClub player={player} />
                        <span className={styles.playerPosition} title={player.positions ?? undefined}>
                          {[player.age, player.positions].filter(Boolean).join(" · ")}
                        </span>
                      </small>
                    </div>
                  </div>
                </th>
                <td>{player.bestRole || "Role unknown"}<small>{player.knowledge || "Knowledge unknown"}</small></td>
                <td>{fitLabel(fit)}<small>{coverage(fit)}</small></td>
                <td>{player.value || "Unknown"}</td><td>{player.wage || "Unknown"}</td>
              </tr>;
            })}</tbody>
          </table>
        </div>}
    </div>
    {showComparison && <ComparePlayers players={comparison} profile={profile} remove={remove} busy={busy} />}
  </section>;
}
