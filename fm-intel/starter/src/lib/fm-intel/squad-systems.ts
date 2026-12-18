const fullBacks = ["GK", "DR", "DCR", "DCL", "DL"];

// These are explicit pitch assignments for FM formation keys. The live catalog decides which keys can be used.
const layouts: Record<string, readonly string[]> = {
  "4231DMWide": [...fullBacks, "DMR", "DML", "AMR", "AMC", "AML", "ST"],
  "433DMWide": [...fullBacks, "DM", "MCR", "MCL", "AMR", "AML", "ST"],
  "424DMWide": [...fullBacks, "DMR", "DML", "AMR", "AML", "STR", "STL"],
  "4141DM": [...fullBacks, "DM", "MR", "MCR", "MCL", "ML", "ST"],
  "44112DM": [...fullBacks, "DMR", "DML", "MR", "ML", "AMC", "ST"],
  "4222DM": [...fullBacks, "DMR", "DML", "MR", "ML", "STR", "STL"],
  "442DiamondNarrow": [...fullBacks, "DM", "MCR", "MCL", "AMC", "STR", "STL"],
  "343DMWide": ["GK", "DCR", "DC", "DCL", "WBR", "WBL", "DMR", "DML", "AMR", "AML", "ST"],
};

export type Formation = { key: string; label: string; positions: readonly string[] };
export type RatedRole = { key: string; label: string; rating: string | null };
type RoleFit = ReadonlyMap<string, ReadonlyMap<number, RatedRole>>;
type Placement = { playerId: number; position: string; role: RatedRole };
type Match = { score: number; movement: number; placements: Placement[] };
type System = {
  key: string;
  ip: Formation;
  oop: Formation;
  score: number;
  lineup: { playerId: number; ip: Placement; oop: Placement }[];
};

export function formationChoices(options: { key: string; label: string }[], observed?: Formation) {
  return options.flatMap((option): Formation[] => {
    const positions = layouts[option.key] ?? (option.key === observed?.key ? observed.positions : undefined);
    return positions?.length === 11 && new Set(positions).size === 11 && positions.includes("GK")
      ? [{ ...option, positions }] : [];
  });
}

const sided: Record<string, string> = {
  DCL: "DC", DCR: "DC", DML: "DM", DMR: "DM", MCL: "MC", MCR: "MC",
  AMCL: "AMC", AMCR: "AMC", STL: "ST", STR: "ST",
};

export function basePosition(position: string) {
  return sided[position] ?? position;
}

export function roleRating(value: string | null | undefined) {
  return Number(value?.match(/^\d+/)?.[0] ?? 0);
}

type Path = { placement: Placement; previous?: Path };

function matchFormation(formation: Formation, playerIds: readonly number[], fits: RoleFit, anchor?: Match): Match | null {
  const positions = formation.positions;
  const startingPositions = new Map(anchor?.placements.map(({ playerId, position }) => [playerId, position]));
  const keeper = anchor?.placements.find(({ position }) => position === "GK")?.playerId;
  const complete = (1 << positions.length) - 1;
  const scores = new Float64Array(complete + 1).fill(-1);
  const movements = new Uint16Array(complete + 1);
  const paths = new Array<Path | undefined>(complete + 1);
  scores[0] = 0;

  for (const playerId of playerIds) {
    const start = startingPositions.get(playerId);
    const eligible = positions.flatMap((position, index) => {
      if (keeper !== undefined && (position === "GK") !== (playerId === keeper)) return [];
      const role = fits.get(basePosition(position))?.get(playerId);
      const score = roleRating(role?.rating);
      if (!role || score <= 0) return [];
      const crossesPitch = (start?.endsWith("L") && position.endsWith("R")) ||
        (start?.endsWith("R") && position.endsWith("L"));
      // Break equal role fits by avoiding cross-pitch switches first, then any position change.
      const changesPosition = start !== undefined && start !== position;
      const movement = Number(changesPosition) + (crossesPitch ? positions.length : 0);
      return [{ bit: 1 << index, score, movement, placement: { playerId, position, role } }];
    });
    // Visiting masks in descending order prevents assigning a player twice in the same pass.
    for (let mask = complete - 1; mask >= 0; mask--) {
      if (scores[mask] < 0) continue;
      for (const { bit, score, movement, placement } of eligible) {
        if (mask & bit) continue;
        const occupied = mask | bit;
        const next = scores[mask] + score;
        const nextMovement = movements[mask] + movement;
        if (next < scores[occupied] || (next === scores[occupied] && nextMovement >= movements[occupied])) continue;
        scores[occupied] = next;
        movements[occupied] = nextMovement;
        paths[occupied] = { placement, previous: paths[mask] };
      }
    }
  }

  if (scores[complete] < 0) return null;
  const placements: Placement[] = [];
  for (let path = paths[complete]; path; path = path.previous) placements.push(path.placement);
  placements.sort((a, b) => positions.indexOf(a.position) - positions.indexOf(b.position));
  return { score: scores[complete], movement: movements[complete], placements };
}

export function rankSquadSystems(
  formations: { ip: Formation[]; oop: Formation[] }, playerIds: number[], roleFit: { ip: RoleFit; oop: RoleFit },
) {
  const inPossession = formations.ip.map((formation) => [formation, matchFormation(formation, playerIds, roleFit.ip)] as const);
  const outOfPossession = formations.oop.map((formation) => [formation, matchFormation(formation, playerIds, roleFit.oop)] as const);
  const ranked: System[] = [];
  for (const [ip, bestIp] of inPossession) {
    for (const [oop, bestOop] of outOfPossession) {
      const key = ip.key + "/" + oop.key;
      const candidates = [[bestIp, true], [bestOop, false]] as const;
      let best: System | undefined;
      let bestMovement = Infinity;
      for (const [anchor, startsInPossession] of candidates) {
        if (!anchor) continue;
        const ids = anchor.placements.map((player) => player.playerId);
        const other = startsInPossession
          ? matchFormation(oop, ids, roleFit.oop, anchor)
          : matchFormation(ip, ids, roleFit.ip, anchor);
        if (!other) continue;
        const score = anchor.score + other.score;
        if (best && (best.score > score || (best.score === score && bestMovement <= other.movement))) continue;
        const ipMatch = startsInPossession ? anchor : other;
        const oopMatch = startsInPossession ? other : anchor;
        const outById = new Map(oopMatch.placements.map((player) => [player.playerId, player]));
        bestMovement = other.movement;
        best = { key, ip, oop, score,
          lineup: ipMatch.placements.map((player) => ({ playerId: player.playerId, ip: player, oop: outById.get(player.playerId)! })) };
      }
      if (best) ranked.push(best);
    }
  }

  const ordered = ranked.sort((a, b) => b.score - a.score);
  const shortlist: System[] = [];
  const seenIp = new Set<string>();
  const seenOop = new Set<string>();
  for (const plan of ordered) {
    if (seenIp.has(plan.ip.key) && seenOop.has(plan.oop.key)) continue;
    shortlist.push(plan);
    seenIp.add(plan.ip.key);
    seenOop.add(plan.oop.key);
  }
  return [...shortlist, ...ordered.filter((plan) => !shortlist.includes(plan))].slice(0, 5);
}
