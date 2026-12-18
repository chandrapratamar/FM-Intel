import { strict as assert } from "node:assert";
import { createServer } from "node:http";
import { test } from "node:test";
import { ensureService, probeService } from "./start-fm-intel.mjs";

test("reuses the expected listener without starting another process", async (t) => {
  const server = createServer((_request, response) => response.end("Healthy"));
  t.after(() => server.close());
  await new Promise((resolve) => server.listen(0, "127.0.0.1", resolve));
  const url = "http://127.0.0.1:" + server.address().port + "/health";
  let launched = false;
  await ensureService({ name: "api", url, matches: (body) => body === "Healthy",
    launch() { launched = true; } });
  assert.equal(launched, false);
});

test("preserves another service using a required port", async (t) => {
  const server = createServer((_request, response) => {
    response.writeHead(302, { Location: "/elsewhere" });
    response.end();
  });
  t.after(() => server.close());
  await new Promise((resolve) => server.listen(0, "127.0.0.1", resolve));
  const url = "http://127.0.0.1:" + server.address().port + "/fm-intel";
  const matches = (body) => body.includes("<title>FM Intel</title>");
  assert.equal(await probeService(url, matches), "other");
  await assert.rejects(ensureService({ name: "next", url, matches, launch() { assert.fail("Tried to start a second listener"); } }),
    /another response is already using/);
});
