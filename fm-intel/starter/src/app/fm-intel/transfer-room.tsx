"use client";

import { useEffect, useRef, useState } from "react";
import { Renderer } from "@openuidev/react-lang";
import { profileFilters, searchFilters, type SearchFilters } from "@/lib/fm-intel/transfer-contract";
import type { Candidate, GameFilters, RecruitmentSnapshot, ScoutingLists, SearchOutcome, SearchView, ShortlistOutcome, TransferBrief } from "@/lib/fm-intel/transfer-model";
import { RejectedRequest, tacticRequest } from "./tactic-builder";
import { CurrentFilters, FilterEditor, ProposedFilters } from "./transfer-filters";
import { recruitmentLibrary, TransferProfileAction } from "./transfer-library";
import { PlayerClub, TransferResults } from "./transfer-results";
import { PlayerFace } from "./player-face";
import { OperationReceipt } from "./operation-receipt";
import { AnalysisPreview } from "./analysis-preview";
import { ActionButton } from "./action-button";
import { requestAnalysis } from "@/lib/fm-intel/analysis-stream";
import type { ReceiptFact } from "./operation-receipt";
import shared from "./builder.module.css";
import styles from "./transfer.module.css";

const endpoint = "/api/fm-intel/transfer";
type Stage = "brief" | "filters" | "search-review" | "results" | "shortlist" | "shortlist-review";
type SearchReview = { id: string; filters: SearchFilters; before: GameFilters };
type ListReview = { id: string; shortlist: string; players: { id: number; name: string }[] };
type TransferOutcome = { kind: "search"; result: SearchOutcome } |
  { kind: "shortlist"; result: ShortlistOutcome; review: ListReview };

function money(value: number | null | undefined, currency: string) {
  return value == null ? "Unknown" : new Intl.NumberFormat("en-GB", { style: "currency", currency,
    maximumFractionDigits: 0 }).format(value);
}

function RecruitmentStats({ squadCounts, budget }: RecruitmentSnapshot) {
  return <dl className={styles.summaryStats} aria-label="Squad and recruitment budget">
    <div><dt>With club</dt><dd>{squadCounts.withClub}</dd></div>
    <div><dt>Loaned out</dt><dd>{squadCounts.loanedOut}</dd></div>
    {squadCounts.unverifiedLoans > 0 && <div><dt>Loan direction unverified</dt><dd>{squadCounts.unverifiedLoans}</dd></div>}
    {budget && <>
      <div><dt>Transfer budget</dt><dd>{money(budget.transferBudget, budget.currency)}</dd></div>
      <div><dt>Weekly wage room</dt><dd>{money(budget.wages?.weeklyRemaining, budget.currency)}</dd></div>
    </>}
  </dl>;
}

function TransferReceipt({ outcome, playersById }: { outcome: TransferOutcome; playersById: ReadonlyMap<number, Candidate> }) {
  if (outcome.kind === "search") {
    const { result } = outcome;
    const title = result.status === "verified" ? "Player search complete"
      : result.status === "partial" ? "Player search partly verified" : "Player search unverified";
    const facts: ReceiptFact[] = [];
    if (result.total != null) facts.push({ label: "Matches in FM", value: result.total.toLocaleString() });
    if (result.view) facts.push({ label: "Players shown", value: String(result.view.candidates.players.length) });
    return <OperationReceipt status={result.status} title={title} destination="FM Player Search"
      facts={facts} message={result.message} detailLabel={result.activeFilters ? "View filters read back from FM" : "View search details"}>
      {result.activeFilters || result.notes?.length ? <>
        {result.activeFilters && <CurrentFilters filters={result.activeFilters} />}
        {result.notes?.length ? <ul>{result.notes.map((note, index) => <li key={index}>{note}</li>)}</ul> : null}
      </> : null}
    </OperationReceipt>;
  }

  const { result, review } = outcome;
  const count = result.verifiedIds.length;
  const title = result.status === "verified" ? (count === 1 ? "Player added to shortlist" : count + " players added to shortlist")
    : "Shortlist update";
  const facts = result.status === "verified" ? undefined
    : [{ label: "Players verified", value: count + " of " + review.players.length }];
  const players = <ul className={styles.receiptPlayers} aria-label="Shortlist player outcomes">
    {review.players.map(({ id, name }) => <li key={id} className={styles.playerIdentity}>
      <PlayerFace id={id} name={name} />
      <div className={styles.playerDetails}>
        <strong>{name}</strong>
        <PlayerClub player={playersById.get(id)} />
        {result.status !== "verified" && <small>{result.verifiedIds.includes(id) ? "Verified"
          : result.reportedIds.includes(id) ? "FM reported the add" : "Unconfirmed"}</small>}
      </div>
    </li>)}
  </ul>;
  return <OperationReceipt title={title} status={result.status} destination={review.shortlist + " · One month"}
    facts={facts} message={result.message} summaryContent={players} detailLabel="View shortlist notes">
    {result.notes?.length ? <ul>{result.notes.map((note, index) => <li key={index}>{note}</li>)}</ul> : null}
  </OperationReceipt>;
}

export function TransferRoom({ ready }: { ready: boolean }) {
  const [stage, setStage] = useState<Stage>("brief");
  const [brief, setBrief] = useState<TransferBrief | null>(null);
  const [profileIndex, setProfileIndex] = useState<number | null>(null);
  const [filters, setFilters] = useState<SearchFilters>({});
  const [review, setReview] = useState<SearchReview | null>(null);
  const [view, setView] = useState<SearchView | null>(null);
  const [selected, setSelected] = useState<number[]>([]);
  const [lists, setLists] = useState<ScoutingLists | null>(null);
  const [shortlist, setShortlist] = useState("");
  const [listReview, setListReview] = useState<ListReview | null>(null);
  const [busy, setBusy] = useState<string | null>(null);
  const [previewProgram, setPreviewProgram] = useState("");
  const [previewRecruitment, setPreviewRecruitment] = useState<RecruitmentSnapshot>();
  const [error, setError] = useState("");
  const [outcome, setOutcome] = useState<TransferOutcome | null>(null);
  const paneHeading = useRef<HTMLHeadingElement>(null);
  const resultsHeading = useRef<HTMLHeadingElement>(null);
  const profile = profileIndex === null ? undefined : brief?.profiles[profileIndex];

  useEffect(() => {
    if (stage === "results") resultsHeading.current?.focus({ preventScroll: true });
    if (stage !== "brief" && stage !== "results") paneHeading.current?.focus();
  }, [stage]);

  async function perform<T>(action: Record<string, unknown> & { action: string },
    accept: (value: T) => void, onFailure?: (failure: unknown) => void,
  ) {
    if (busy) return;
    setBusy(action.action);
    setPreviewProgram("");
    setPreviewRecruitment(undefined);
    setError("");
    try {
      const result = action.action === "analyse"
        ? await requestAnalysis<T>(endpoint, action, setPreviewProgram, (progress) => {
          if (progress.recruitmentPreview) setPreviewRecruitment(progress.recruitmentPreview);
        })
        : await tacticRequest<T>(action, endpoint);
      accept(result);
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : "Transfer Room could not complete the request.");
      onFailure?.(failure);
    } finally {
      setPreviewProgram("");
      setPreviewRecruitment(undefined);
      setBusy(null);
    }
  }

  function analyse() {
    void perform<TransferBrief>({ action: "analyse" }, (result) => {
      setBrief(result);
      setProfileIndex(null);
      setView(null);
      setSelected([]);
      setOutcome(null);
    });
  }

  function chooseProfile(index: number) {
    const next = brief?.profiles[index];
    if (!next || busy) return;
    setProfileIndex(index);
    setFilters(profileFilters(next));
    setView(null);
    setSelected([]);
    setError("");
    setOutcome(null);
    setStage("filters");
  }

  function prepareSearch() {
    const parsed = searchFilters.safeParse(filters);
    if (!parsed.success) {
      setError(parsed.error.issues[0]?.message ?? "Check your search filters.");
      return;
    }
    void perform<SearchReview>({ action: "reviewSearch", filters: parsed.data }, (result) => {
      setReview(result);
      setStage("search-review");
    });
  }

  function search() {
    if (!review) return;
    setOutcome(null);
    function finish(result: SearchOutcome) {
      setOutcome({ kind: "search", result });
      setView(result.view ?? null);
      setReview(null);
      setSelected([]);
      setStage(result.view ? "results" : "filters");
    }
    void perform<SearchOutcome>({ action: "search", id: review.id }, finish, (failure) => {
      if (failure instanceof RejectedRequest) {
        setReview(null);
        setStage("filters");
      } else {
        setError("");
        finish({ status: "unverified", message: "FM did not return a confirmation. Check Player Search in FM before trying again." });
      }
    });
  }

  function openShortlist() {
    void perform<ScoutingLists>({ action: "lists" }, (result) => {
      setLists(result);
      setShortlist(result.shortlists.find((list) => list.isSelected)?.name ?? result.shortlists[0]?.name ?? "");
      setStage("shortlist");
    });
  }

  function checkShortlist() {
    if (!view || !shortlist || !selected.length) return;
    void perform<ListReview>({ action: "reviewShortlist", viewId: view.viewId, playerIds: selected, shortlist }, (result) => {
        setListReview(result);
        setStage("shortlist-review");
      });
  }

  function confirmShortlist() {
    if (!listReview) return;
    const approved = listReview;
    setOutcome(null);
    function finish(result: ShortlistOutcome) {
      setListReview(null);
      setOutcome({ kind: "shortlist", review: approved, result });
      setSelected([]);
      setStage("results");
    }
    void perform<ShortlistOutcome>({ action: "shortlist", id: approved.id }, finish, (failure) => {
      if (failure instanceof RejectedRequest) {
        setListReview(null);
        setStage("shortlist");
      } else {
        setError("");
        finish({ status: "unverified", reportedIds: [], verifiedIds: [],
          message: "FM did not return a confirmation. Check the destination shortlist in FM before trying again." });
      }
    });
  }

  const candidates = view?.candidates.players ?? [];
  const chosenPlayers = candidates.filter((player) => selected.includes(player.id));
  const playersById = new Map(candidates.map((player) => [player.id, player]));

  return <section className={stage === "results" ? shared.builder + " " + styles.resultStage : shared.builder}
    aria-labelledby="transfer-room" data-transfer-results={stage === "results" ? "" : undefined}
    data-analysis-running={busy === "analyse" ? "" : undefined}>
    <header className={shared.header}>
      <h2 id="transfer-room">Transfer Room</h2>
      {stage === "brief" && <div className={styles.toolbar}>
        {view && <button className={styles.secondary} type="button" disabled={!!busy} onClick={() => setStage("results")}>Back to results</button>}
        <ActionButton label="Analyse Squad Needs" className={shared.analyseButton}
          busy={busy === "analyse"} disabled={!ready || !!busy} onClick={analyse} />
      </div>}
      {(stage === "filters" || stage === "results") && (
        <button className={styles.secondary} type="button" disabled={!!busy} onClick={() => setStage("brief")}>Priorities</button>
      )}
    </header>
    {!brief && !busy && <p className={shared.status}>Identify squad gaps and build recruitment profiles.</p>}
    {busy === "analyse" && previewRecruitment && <div data-analysis-preview="RecruitmentPlan-evidence">
      <RecruitmentStats {...previewRecruitment} />
    </div>}
    {busy === "analyse" && previewProgram && <AnalysisPreview library={recruitmentLibrary} program={previewProgram} root="RecruitmentPlan" />}
    {error && <p className={styles.feedback} data-error role="alert">{error}</p>}
    {outcome && (stage === "results" || (stage === "filters" && outcome.kind === "search" && !outcome.result.view)) &&
      <TransferReceipt outcome={outcome} playersById={playersById} />}

    {brief && <div hidden={stage !== "brief"}>
      <RecruitmentStats {...brief} />
      <TransferProfileAction.Provider value={busy ? null : chooseProfile}>
        <Renderer library={recruitmentLibrary} response={brief.program} />
      </TransferProfileAction.Provider>
      {brief.notices.length > 0 && <details className={styles.notes}>
        <summary>Source notes</summary>
        <ul>{brief.notices.map((notice) => <li key={notice}>{notice}</li>)}</ul>
      </details>}
    </div>}

    {stage === "filters" && profile && <section className={styles.panel} aria-labelledby="transfer-filter-editor">
      <header className={styles.sectionHeader}>
        <div>
          <h3 id="transfer-filter-editor" ref={paneHeading} tabIndex={-1}>Search filters</h3>
          <p className={styles.muted}>{profile.position} · {profile.role}</p>
        </div>
      </header>
      <FilterEditor filters={filters} disabled={!!busy} change={(value) => { setFilters(value); setError(""); }} />
      <footer className={styles.panelActions}>
        <button type="button" disabled={!!busy} onClick={() => setStage(view ? "results" : "brief")}>
          {view ? "Back to results" : "Back to priorities"}
        </button>
        <ActionButton className={styles.primary} label="Review Search Filters" busy={busy === "reviewSearch"}
          disabled={!ready || !!busy} onClick={prepareSearch} />
      </footer>
    </section>}

    {stage === "search-review" && review && <section className={styles.review} aria-labelledby="transfer-search-review">
      <header className={styles.sectionHeader}>
        <div>
          <h3 id="transfer-search-review" ref={paneHeading} tabIndex={-1}>Review player search</h3>
          <p className={styles.muted}>{profile?.position} · {profile?.role}</p>
        </div>
      </header>
      <div className={styles.reviewGrid}>
        <div><h4>Current FM filters</h4><CurrentFilters filters={review.before} /></div>
        <div><h4>Proposed filters</h4><ProposedFilters filters={review.filters} /></div>
      </div>
      <footer className={styles.reviewActions}>
        <p>Confirm to replace the current Player Search filters in FM.</p>
        <div className={styles.toolbar}>
          <button type="button" onClick={() => { setReview(null); setStage("filters"); }} disabled={!!busy}>Back to filters</button>
          <ActionButton className={styles.primary} label="Confirm Search" busy={busy === "search"}
            onClick={search} disabled={!ready || !!busy} />
        </div>
      </footer>
    </section>}

    {view && <div hidden={stage !== "results"} className={styles.resultsPane}>
      <TransferResults key={view.viewId} view={view} profile={profile} selected={selected} changeSelection={setSelected}
        edit={() => setStage("filters")} shortlist={openShortlist} ready={ready} busy={!!busy}
        openingShortlist={busy === "lists"} heading={resultsHeading} />
    </div>}

    {stage === "shortlist" && lists && <section className={styles.panel} aria-labelledby="transfer-shortlist-picker">
      <div className={styles.sectionHeader}>
        <h3 id="transfer-shortlist-picker" ref={paneHeading} tabIndex={-1}>Shortlist selected players</h3>
      </div>
      <div className={styles.reviewGrid}>
        <div>
          <h4>Selected players</h4>
          <ul className={styles.playerList + " " + styles.reviewPlayers}>{chosenPlayers.map((player) => <li key={player.id}>
            <div className={styles.playerIdentity}>
              <PlayerFace id={player.id} name={player.name} />
              <strong>{player.name}</strong>
            </div>
            <PlayerClub player={player} />
          </li>)}</ul>
        </div>
        <div>
          <h4>Destination</h4>
          {lists.shortlists.length > 0 ? <label className={styles.listPicker}>FM shortlist
            <select value={shortlist} disabled={!!busy} onChange={(event) => setShortlist(event.target.value)}>
              {lists.shortlists.map((list) => <option key={list.name} value={list.name}>{list.name} · {list.players} players</option>)}
            </select>
          </label> : <p className={styles.muted}>Create a shortlist in FM, then reopen this picker.</p>}
        </div>
      </div>
      <footer className={styles.panelActions}>
        <button type="button" disabled={!!busy} onClick={() => setStage("results")}>Back to results</button>
        <ActionButton className={styles.primary} label="Review Shortlist Additions" busy={busy === "reviewShortlist"}
          disabled={!ready || !!busy || !shortlist || !selected.length} onClick={checkShortlist} />
      </footer>
    </section>}

    {stage === "shortlist-review" && listReview && <section className={styles.review} aria-labelledby="transfer-shortlist-review">
      <header className={styles.sectionHeader}>
        <div>
          <h3 id="transfer-shortlist-review" ref={paneHeading} tabIndex={-1}>Review shortlist additions</h3>
          <p className={styles.muted}>{listReview.players.length} {listReview.players.length === 1 ? "player" : "players"} ready to add</p>
        </div>
      </header>
      <div className={styles.reviewGrid}>
        <div>
          <h4>Players to add</h4>
          <ul className={styles.playerList + " " + styles.reviewPlayers}>{listReview.players.map((player) => <li key={player.id}>
            <div className={styles.playerIdentity}>
              <PlayerFace id={player.id} name={player.name} />
              <strong>{player.name}</strong>
            </div>
            <PlayerClub player={playersById.get(player.id)} />
          </li>)}</ul>
        </div>
        <div>
          <h4>Destination</h4>
          <dl className={styles.filterSummary}>
            <div><dt>FM shortlist</dt><dd><strong>{listReview.shortlist}</strong></dd></div>
            <div><dt>Duration</dt><dd>One month</dd></div>
          </dl>
        </div>
      </div>
      <footer className={styles.panelActions}>
        <button type="button" onClick={() => { setListReview(null); setStage("shortlist"); }} disabled={!!busy}>Back to shortlist</button>
        <ActionButton className={styles.primary} label="Confirm Shortlist Additions" busy={busy === "shortlist"}
          disabled={!ready || !!busy} onClick={confirmShortlist} />
      </footer>
    </section>}
  </section>;
}
