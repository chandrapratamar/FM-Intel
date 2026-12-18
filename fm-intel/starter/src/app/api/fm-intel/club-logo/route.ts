import { serveGameGraphic } from "@/lib/fm-intel/game-graphics";

export const runtime = "nodejs";

export function GET(request: Request) {
  return serveGameGraphic(request, "club");
}
