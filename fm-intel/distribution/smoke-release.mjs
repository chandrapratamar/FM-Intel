import assert from "node:assert/strict";
import { spawn } from "node:child_process";
import { once } from "node:events";
import { access, mkdtemp, readFile } from "node:fs/promises";
import { createServer } from "node:net";
import { join, resolve } from "node:path";
import { setTimeout as delay } from "node:timers/promises";

const [installedRuntime, scratch] = process.argv.slice(2);
if (!installedRuntime || !scratch) throw new Error("Pass the installed runtime directory and a scratch directory.");
const runtime = resolve(installedRuntime);
const profile = await mkdtemp(join(resolve(scratch), "FM Intel smoke "));
const origin = "http://127.0.0.1:3190";
const api = "http://localhost:5120";
const keyPath = join(profile, "openui.key");
const syntheticKey = "smoke-test-synthetic-key";
const node = join(runtime, "node", "node.exe");

async function assertPortFree(port) {
  const listener = createServer();
  listener.listen(port);
  await once(listener, "listening");
  await new Promise((done, reject) => listener.close((error) => error ? reject(error) : done()));
}

for (const port of [3190, 5120, 5121]) await assertPortFree(port);
await assert.rejects(access(join(runtime, "web", ".env")), { code: "ENOENT" });
const simulatedGame = spawn(node, ["-e", "setInterval(() => {}, 1000)"], { windowsHide: true, stdio: "ignore" });
const gameExit = once(simulatedGame, "exit");
const launcher = spawn(node, [join(runtime, "start-fm-intel.mjs")], {
  windowsHide: true,
  cwd: profile,
  env: {
    SystemRoot: process.env.SystemRoot,
    PATH: join(process.env.SystemRoot, "System32"),
    LOCALAPPDATA: profile,
    FM_INTEL_LOG_DIR: join(profile, "Logs"),
    FM_INTEL_GAME_PID: String(simulatedGame.pid),
  },
});
const launcherExit = once(launcher, "exit");
let output = "";
launcher.stdout.setEncoding("utf8").on("data", (chunk) => { output += chunk; });
launcher.stderr.setEncoding("utf8").on("data", (chunk) => { output += chunk; });

async function until(check, timeout, message) {
  const deadline = Date.now() + timeout;
  while (Date.now() < deadline) {
    if (await check()) return;
    await delay(100);
  }
  throw new Error(message + "\n" + output);
}

try {
  await until(() => output.includes("FM Intel is available"), 65_000, "The installed launcher did not report readiness.");
  const html = await (await fetch(origin + "/fm-intel")).text();
  assert.match(html, /<title>FM Intel<\/title>/);
  const asset = html.match(/href="(\/_next\/static\/[^"]+\.css)"/)?.[1];
  assert.ok(asset, "Production CSS link is missing.");
  assert.equal((await fetch(origin + asset)).status, 200);
  assert.equal((await fetch(origin + "/fm-intel-fonts/archivo-latin-wdth-normal.woff2")).status, 200);
  assert.equal((await fetch(api + "/health")).status, 200);
  const overview = await fetch(origin + "/api/fm-intel?section=overview");
  assert.equal(overview.status, 200, "The packaged web, MCP and API chain should handle FM being closed.");
  assert.equal((await overview.json()).status, "offline");

  const setup = origin + "/api/fm-intel/setup";
  assert.deepEqual(await (await fetch(setup)).json(), { installed: true, configured: false });
  const save = (requestOrigin) => fetch(setup, { method: "POST",
    headers: { "Content-Type": "application/json", Origin: requestOrigin }, body: JSON.stringify({ key: syntheticKey }) });
  assert.equal((await save("https://example.invalid")).status, 403);
  assert.equal((await save(origin)).status, 200);
  assert.equal((await readFile(keyPath, "utf8")).trim(), syntheticKey);
  assert.deepEqual(await (await fetch(setup)).json(), { installed: true, configured: true });
} finally {
  simulatedGame.kill();
  await gameExit;
  await until(() => launcher.exitCode !== null, 12_000, "The launcher did not stop after its owner exited.");
  assert.equal((await launcherExit)[0], 0);
}

for (const port of [3190, 5120]) await assertPortFree(port);
console.log("Installed services passed startup, assets, MCP offline status, key setup and shutdown checks.");
