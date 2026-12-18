export type OperationStatus = "verified" | "partial" | "unverified";

export function shortlistOutcomeStatus(requested: number, reported: number, verified: number): OperationStatus {
  if (verified === requested) return "verified";
  if (Math.max(reported, verified) > 0 && Math.max(reported, verified) < requested) return "partial";
  return "unverified";
}
