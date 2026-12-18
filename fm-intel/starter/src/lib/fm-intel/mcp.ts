import { resolve } from "node:path";
import { Client } from "@modelcontextprotocol/sdk/client/index.js";
import { StdioClientTransport } from "@modelcontextprotocol/sdk/client/stdio.js";

const reads = {
  get_status: {},
  get_matches: { includeFriendlies: false },
  get_tactics: {},
  get_tactic_options: {},
  get_squad: { includeAttributes: true, includeStats: true },
  get_fitness: {},
  get_finances: {},
  get_scouting: {},
};
type Read = keyof typeof reads;
const oppositionReads = ["get_team", "get_opposition_report", "get_expected_lineup", "get_expected_tactics", "get_formation_analysis", "get_goal_analysis"] as const;
type OppositionRead = (typeof oppositionReads)[number];

let connection: Promise<Client> | undefined;

function connect(): Promise<Client> {
  if (connection) return connection;

  const bundled = process.env.FM_INTEL_MCP_EXE;
  const server = process.env.FM_INTEL_MCP_DLL ??
    resolve(process.cwd(), "../../src/McpServer/bin/Debug/net10.0/McpServer.dll");
  const client = new Client({ name: "fm-intel", version: "0.1.0" });
  const transport = new StdioClientTransport({
    command: bundled ?? process.env.FM_INTEL_DOTNET_EXE ?? "dotnet",
    args: bundled ? [] : [server],
    // FM Intel confirms each write in its own review before calling this private MCP instance.
    ...(bundled ? { env: { MCPFM_WRITES: "auto" }, cwd: resolve(bundled, "..") } : {}),
    stderr: "ignore",
  });

  client.onclose = () => {
    if (connection === connecting) connection = undefined;
  };
  const connecting = client.connect(transport, { timeout: 8_000 }).then(() => client);
  connection = connecting;
  void connecting.catch(async () => {
    if (connection === connecting) connection = undefined;
    await client.close().catch(() => undefined);
  });
  return connecting;
}

async function callGame(tool: Read | OppositionRead | "get_role_fit" | "set_tactic" | "get_scouted_players" | "run_player_search" | "shortlist_players", args: Record<string, unknown>, timeout: number) {
  const client = await connect();
  const response = await client.callTool({ name: tool, arguments: args }, undefined, {
    timeout,
  });

  if (response.isError) throw new Error("FM rejected the request.");
  const content = response.content;
  const text = Array.isArray(content) ? content.find((item) => item.type === "text")?.text : undefined;
  const payload = response.structuredContent ?? (typeof text === "string" ? JSON.parse(text) : null);

  if (!payload || typeof payload !== "object") throw new Error("FM data is unavailable.");
  if ("error" in payload) {
    const detail = "detail" in payload ? payload.detail : null;
    if (detail && typeof detail === "object" && "errors" in detail && detail.errors && typeof detail.errors === "object") {
      throw new Error(Object.values(detail.errors).flat().join(" "));
    }
    throw new Error("FM could not complete this request.");
  }
  return payload;
}

export function readGame(tool: Read): Promise<unknown> {
  return callGame(tool, reads[tool], 20_000);
}

export function readRoleFit(position: string, inPossession: boolean, top = 12, includeKeyAttributes = true) {
  return callGame("get_role_fit", { position, inPossession, top, includeKeyAttributes }, 20_000);
}

export function editTactic(args: Record<string, unknown>, apply: boolean) {
  return callGame("set_tactic", { ...args, apply }, apply ? 185_000 : 60_000);
}

export function readOpposition(tool: OppositionRead, team: string) {
  return callGame(tool, { team }, 20_000);
}

export function readSquadWithContracts(includeStats = true) {
  return callGame("get_squad", { includeAttributes: true, includeStats, includeContract: true }, 20_000);
}

export function readTransferPlayers(source: "search" | "shortlist", limit: number) {
  return callGame("get_scouted_players", { source, limit, includeAttributes: source === "search" }, 60_000);
}

export function runPlayerSearch(filters: Record<string, unknown>, apply: boolean) {
  return callGame("run_player_search", { ...filters, apply }, 90_000);
}

export function changeShortlist(playerIds: number[], shortlist: string, apply: boolean, expectedPlayers?: number) {
  return callGame("shortlist_players", { playerIds, shortlist, duration: "OneMonth", apply, expectedPlayers }, 90_000);
}
