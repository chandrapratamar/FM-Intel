"use client";

import { familiarity, grades, interestLevels, interestTypes, positions, quickFilters } from "@/lib/fm-intel/transfer-contract";
import type { SearchFilters } from "@/lib/fm-intel/transfer-contract";
import type { GameFilters } from "@/lib/fm-intel/transfer-model";
import styles from "./transfer.module.css";

export function FilterEditor({ filters, change, disabled }: {
  filters: SearchFilters; change: (value: SearchFilters) => void; disabled: boolean;
}) {
  function toggle<T extends string>(items: T[] | undefined, value: T) {
    return items?.includes(value) ? items.filter((item) => item !== value) : [...(items ?? []), value];
  }

  return <fieldset disabled={disabled} className={styles.filters}>
    <legend className={styles.visuallyHidden}>Search filters</legend>
    <div className={styles.fields}>
      <label>Minimum age
        <input type="number" min={15} max={45} value={filters.minAge ?? ""}
          onChange={(event) => change({ ...filters, minAge: event.target.value ? Number(event.target.value) : undefined })} />
      </label>
      <label>Maximum age
        <input type="number" min={15} max={45} value={filters.maxAge ?? ""}
          onChange={(event) => change({ ...filters, maxAge: event.target.value ? Number(event.target.value) : undefined })} />
      </label>
      <label>Position familiarity
        <select value={filters.positionFamiliarity ?? "Natural"} onChange={(event) =>
          change({ ...filters, positionFamiliarity: event.target.value as SearchFilters["positionFamiliarity"] })}>
          {familiarity.map((value) => <option key={value}>{value}</option>)}
        </select>
      </label>
      <label>Move type
        <select value={filters.interestType ?? ""} onChange={(event) =>
          change({ ...filters, interestType: (event.target.value || undefined) as SearchFilters["interestType"] })}>
          <option value="">Current FM setting</option>{interestTypes.map((value) => <option key={value} value={value}>{readable(value)}</option>)}
        </select>
      </label>
      <label>Minimum interest
        <select value={filters.interestLevel ?? ""} onChange={(event) =>
          change({ ...filters, interestLevel: (event.target.value || undefined) as SearchFilters["interestLevel"] })}>
          <option value="">Current FM setting</option>
          {interestLevels.map((value) => <option key={value} value={value}>{readable(value)}</option>)}
        </select>
      </label>
      <label>Minimum scouting grade
        <select value={filters.minScoutingGrade ?? ""} onChange={(event) =>
          change({ ...filters, minScoutingGrade: (event.target.value || undefined) as SearchFilters["minScoutingGrade"] })}>
          <option value="">Any grade</option>{grades.map((value) => <option key={value}>{value}</option>)}
        </select>
      </label>
    </div>
    <fieldset className={styles.optionGroup}>
      <legend>Positions <small>Matches any selected position</small></legend>
      <div className={styles.checks}>
        {positions.map((position) => <label key={position}>
          <input type="checkbox" checked={filters.positions?.includes(position) ?? false}
            onChange={() => change({ ...filters, positions: toggle(filters.positions, position) })} />{position}
        </label>)}
      </div>
    </fieldset>
    <details className={styles.optionGroup}>
      <summary>Quick filters{filters.quickFilters?.length ? " · " + filters.quickFilters.length + " selected" : ""}</summary>
      <div className={styles.checks}>
        {quickFilters.map((filter) => <label key={filter}>
          <input type="checkbox" checked={filters.quickFilters?.includes(filter) ?? false}
            onChange={() => change({ ...filters, quickFilters: toggle(filters.quickFilters, filter) })} />{readable(filter)}
        </label>)}
      </div>
    </details>
  </fieldset>;
}

export function readable(value: string) {
  return value.replace(/([a-z\d])([A-Z])/g, "$1 $2").replace(/([A-Z])([A-Z][a-z])/g, "$1 $2");
}

export function ProposedFilters({ filters }: { filters: SearchFilters }) {
  return <dl className={styles.filterSummary}>
    <div><dt>Positions</dt><dd>{filters.positions?.join(", ") || "Any position"}</dd></div>
    <div><dt>Age</dt><dd>{filters.minAge === undefined && filters.maxAge === undefined
      ? "Any age" : [filters.minAge === undefined ? null : "From " + filters.minAge,
        filters.maxAge === undefined ? null : "Up to " + filters.maxAge].filter(Boolean).join(" · ")}</dd></div>
    {filters.positions?.length ? <div><dt>Familiarity</dt><dd>{filters.positionFamiliarity ?? "Natural"}</dd></div> : null}
    <div><dt>Quick filters</dt><dd>{filters.quickFilters?.map(readable).join(", ") || "None"}</dd></div>
    <div><dt>Move type</dt><dd>{filters.interestType ? readable(filters.interestType) : "Keep current setting"}</dd></div>
    <div><dt>Minimum interest</dt><dd>{filters.interestLevel ? readable(filters.interestLevel) : "Keep current setting"}</dd></div>
    <div><dt>Scouting grade</dt><dd>{filters.minScoutingGrade ?? "Any"}</dd></div>
  </dl>;
}

export function CurrentFilters({ filters }: { filters: GameFilters }) {
  return <div className={styles.currentFilters}>
    <dl className={styles.filterSummary}>
      <div><dt>Quick filters</dt><dd>{filters.quickFilters.map(readable).join(", ") || "None"}</dd></div>
      <div><dt>Interest</dt><dd>{[filters.interestType, filters.interestLevel].filter((value): value is string => !!value).map(readable).join(" · ") || "Unset"}</dd></div>
    </dl>
    {filters.rules.length ? <ul>{filters.rules.map((rule, index) => <li key={index}>
      {[rule.name ?? rule.kind, rule.comparison, rule.value].filter(Boolean).join(" · ")}
    </li>)}</ul> : <p>No detailed filters.</p>}
  </div>;
}

