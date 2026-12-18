import { readGame } from "@/lib/fm-intel/mcp";
import { gameStatus, nextCompetitiveFixture, tacticSummary, upcomingMatches } from "@/lib/fm-intel/snapshot";
import type { Overview } from "@/lib/fm-intel/snapshot";

export const runtime = "nodejs";

export async function GET(request: Request) {
  const section = new URL(request.url).searchParams.get("section");
  if (section !== "overview" && section !== "tactics") {
    return Response.json({ message: "Unknown FM Intel request." }, { status: 400 });
  }

  if (section === "tactics") {
    try {
      return Response.json(tacticSummary.parse(await readGame("get_tactics")));
    } catch {
      return Response.json({ message: "Tactics are unavailable. Open the Tactics screen in FM and refresh." }, { status: 503 });
    }
  }

  const overview: Overview = {
    club: null, gameDate: null, status: "offline", fixture: null, fetchedAt: new Date().toISOString(),
  };

  try {
    const status = gameStatus.parse(await readGame("get_status"));
    overview.club = status.club ?? null;
    overview.clubId = status.clubId ?? null;
    overview.gameDate = status.gameDate ?? null;
    if (status.isGameRunning) {
      overview.status = !status.isSaveLoaded ? "no-save" : status.isProcessing ? "processing" : "ready";
    }
  } catch {
    return Response.json(overview, { status: 503 });
  }

  if (overview.status === "ready") {
    try {
      const matches = upcomingMatches.parse(await readGame("get_matches"));
      overview.fixture = nextCompetitiveFixture(matches.upcoming);
    } catch {
      overview.fixtureError = "The fixture list could not be read. Refresh to try again.";
    }
  }

  return Response.json(overview);
}
