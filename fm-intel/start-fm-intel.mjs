import { spawn, spawnSync } from "node:child_process";
import { appendFileSync, closeSync, existsSync, mkdirSync, openSync } from "node:fs";
import { dirname, join } from "node:path";
import { setTimeout as delay } from "node:timers/promises";
import { fileURLToPath, pathToFileURL } from "node:url";

const directory = dirname(fileURLToPath(import.meta.url));
const repository = dirname(directory);
const starter = join(directory, "starter");
const appAddress = "http://127.0.0.1:3190/fm-intel";
const apiAddress = "http://localhost:5120";
const installedDotnet = process.env.ProgramFiles && join(process.env.ProgramFiles, "dotnet", "dotnet.exe");
const dotnet = installedDotnet && existsSync(installedDotnet) ? installedDotnet : "dotnet";
const standalone = join(directory, "web", "server.js");
const packaged = existsSync(standalone);

export function findBuiltDll(root, project, fallback) {
  const paths = [
    join(root, ".artifacts", "read-fixes", "bin", project, "debug", project + ".dll"),
    join(root, fallback, "bin", "Debug", "net10.0", project + ".dll"),
  ];
  const file = paths.find(existsSync);
  if (!file) throw new Error("Build " + project + " before starting FM Intel. Missing " + paths[1]);
  return file;
}

export async function probeService(url, matches, timeout = 1600) {
  try {
    const response = await fetch(url, { redirect: "manual", signal: AbortSignal.timeout(timeout) });
    return response.ok && matches(await response.text()) ? "ready" : "other";
  } catch {
    return "unreachable";
  }
}

function startProcess({ command, args, cwd, name, logDir, env }) {
  const stdout = openSync(join(logDir, name + ".log"), "a");
  let stderr;
  try {
    stderr = openSync(join(logDir, name + "-error.log"), "a");
    return spawn(command, args, {
      cwd, env, windowsHide: true, detached: true,
      stdio: ["ignore", stdout, stderr],
    });
  } finally {
    closeSync(stdout);
    if (stderr !== undefined) closeSync(stderr);
  }
}

function stopOwnProcess(child) {
  if (!child.pid || child.exitCode !== null || child.signalCode !== null) return;
  if (process.platform === "win32") {
    spawnSync("taskkill.exe", ["/PID", String(child.pid), "/T", "/F"], { windowsHide: true, timeout: 5000 });
  } else {
    child.kill();
  }
}

export async function ensureService({ name, url, matches, timeout, logDir, launch }) {
  const initial = await probeService(url, matches);
  if (initial === "ready") return;
  if (initial === "other") {
    throw new Error(name + " could not start because another response is already using " + new URL(url).host + ".");
  }

  const child = startProcess({ ...launch(), name, logDir });
  let launchError;
  child.once("error", (error) => { launchError = error; });
  const deadline = Date.now() + timeout;
  try {
    while (Date.now() < deadline) {
      if (await probeService(url, matches) === "ready") return child;
      if (launchError) throw new Error(name + " could not launch. " + launchError.message);
      if (child.exitCode !== null || child.signalCode !== null) {
        throw new Error(name + " exited during startup. See " + name + "-error.log.");
      }
      await delay(300);
    }
    throw new Error(name + " did not respond in time. See " + name + ".log and " + name + "-error.log.");
  } catch (error) {
    stopOwnProcess(child);
    throw error;
  } finally {
    child.unref();
  }
}

async function main() {
  const logDir = process.env.FM_INTEL_LOG_DIR || join(process.env.LOCALAPPDATA, "FMIntel", "Logs");
  mkdirSync(logDir, { recursive: true });
  const record = (message) => appendFileSync(join(logDir, "startup.log"), new Date().toISOString() + " " + message + "\n");
  const services = [];
  try {
    record("Checking local FM Intel services.");
    services.push(await ensureService({
      name: "api", url: apiAddress + "/health", matches: (body) => body.trim() === "Healthy", timeout: 25_000, logDir,
      launch: () => {
        if (packaged) {
          const cwd = join(directory, "api");
          return { command: join(cwd, "FootballManager.Api.exe"), args: ["--urls", apiAddress], cwd, env: process.env };
        }
        const api = findBuiltDll(repository, "FootballManager.Api", "src/FootballManager/FootballManager.Api");
        return { command: dotnet, args: [api, "--urls", apiAddress], cwd: dirname(api), env: process.env };
      },
    }));
    const webCheck = packaged ? new URL("/api/fm-intel/setup", appAddress).href : appAddress;
    services.push(await ensureService({
      name: "next", url: webCheck,
      matches: (body) => body.includes(packaged ? '"installed":true' : "<title>FM Intel</title>"),
      timeout: 60_000, logDir,
      launch: () => {
        if (packaged) {
          return { command: process.execPath, cwd: dirname(standalone), args: [standalone], env: {
            ...process.env, HOSTNAME: "127.0.0.1", PORT: "3190", NEXT_TELEMETRY_DISABLED: "1",
            FM_INTEL_MCP_EXE: join(directory, "mcp", "McpServer.exe"),
            FM_INTEL_BUNDLED_LOGO_READER: join(directory, "graphics", "fm-intel-bundled-logos.exe"),
            FM_INTEL_OPENUI_KEY_FILE: join(dirname(logDir), "openui.key"),
          } };
        }
        const next = join(starter, "node_modules", "next", "dist", "bin", "next");
        if (!existsSync(next)) throw new Error("Install the FM Intel starter dependencies before starting the workspace.");
        const mcp = findBuiltDll(repository, "McpServer", "src/McpServer");
        return {
          command: process.execPath, cwd: starter,
          args: [next, "dev", "--hostname", "127.0.0.1", "--port", "3190"],
          env: { ...process.env, FM_INTEL_MCP_DLL: mcp, FM_INTEL_DOTNET_EXE: dotnet },
        };
      },
    }));
    record("FM Intel is ready.");
    console.log("FM Intel is available at " + appAddress + ".");
    const gamePid = Number(process.env.FM_INTEL_GAME_PID);
    if (packaged && Number.isSafeInteger(gamePid) && gamePid > 0) {
      for (;;) {
        try { process.kill(gamePid, 0); }
        catch (error) {
          if (error?.code === "ESRCH") break;
          throw error;
        }
        await delay(1500);
      }
    }
  } catch (error) {
    const message = error instanceof Error ? error.message : String(error);
    record(message);
    console.error(message);
    process.exitCode = 1;
  } finally {
    if (packaged) {
      for (const child of services.reverse()) if (child) stopOwnProcess(child);
    }
  }
}

if (process.argv[1] && import.meta.url === pathToFileURL(process.argv[1]).href) {
  await main();
}
