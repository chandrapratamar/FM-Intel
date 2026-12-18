type RecruitmentPlayer = {
  id: number;
  isInjured?: boolean;
  loan?: { isOutgoing?: boolean | null } | null;
};

export function recruitmentRoster<T extends RecruitmentPlayer>(players: T[]) {
  const current = players.filter((player) => !player.loan || player.loan.isOutgoing === false);
  return {
    current,
    currentIds: new Set(current.map((player) => player.id)),
    availableIds: new Set(current.filter((player) => !player.isInjured).map((player) => player.id)),
    counts: {
      withClub: current.length,
      loanedOut: players.filter((player) => player.loan?.isOutgoing === true).length,
      unverifiedLoans: players.filter((player) => player.loan && player.loan.isOutgoing == null).length,
    },
  };
}

export type RecruitmentCounts = ReturnType<typeof recruitmentRoster>["counts"];
