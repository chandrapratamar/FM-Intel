import { deepEqual, equal } from "node:assert/strict";
import { mkdir, mkdtemp, rm, writeFile } from "node:fs/promises";
import { tmpdir } from "node:os";
import { join } from "node:path";
import { test } from "node:test";
import { parseGraphicMappings, readGameGraphic } from "./game-graphics.ts";

test("indexes normal crests and portraits separately even when they share an FM ID", () => {
  const config = [
    '<!-- <record from="wrong" to="graphics/pictures/club/728/logo"/> -->',
    '<record to="graphics/pictures/club/728/logo" from="large/crest"/>',
    '<record from="small" to="graphics/pictures/club/728/icon"/>',
    '<record from="face" to="graphics/pictures/person/728/portrait"/>',
    '<record from="small-face" to="graphics/pictures/person/728/icon"/>',
  ].join("\n");
  deepEqual([...parseGraphicMappings(config)], [
    { kind: "club", id: 728, file: "large/crest" },
    { kind: "face", id: 728, file: "face" },
  ]);
});

test("pack images take priority and absent or unusable mappings fall back to the matching game asset", async () => {
  const sandbox = await mkdtemp(join(tmpdir(), "fm-club-graphics-"));
  const png = Buffer.from("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+aF9sAAAAASUVORK5CYII=", "base64");
  const requestedIds = [];
  const fallback = async (kind, id) => {
    requestedIds.push([kind, id]);
    return id === 188000004 ? null : { type: "image/png", bytes: png };
  };
  try {
    const root = join(sandbox, "graphics");
    process.env.FM_INTEL_GRAPHICS_DIR = root;
    await mkdir(root);
    await writeFile(join(sandbox, "outside.png"), "not a crest");
    await writeFile(join(root, "crest.png"), "fixture crest");
    await writeFile(join(root, "portrait.png"), png);
    await writeFile(join(root, "config.xml"), [
      '<record from="../outside.png" to="graphics/pictures/club/188000001/logo"/>',
      '<record from="crest" to="graphics/pictures/club/188000002/logo"/>',
      '<record from="portrait" to="graphics/pictures/person/188000002/portrait"/>',
      '<record from="file-missing" to="graphics/pictures/person/188000003/portrait"/>',
    ].join("\n"));
    const logo = await readGameGraphic("club", 188000002, fallback);
    equal(logo?.type, "image/png");
    equal(logo?.bytes.toString(), "fixture crest");
    deepEqual(await readGameGraphic("face", 188000002, fallback), { type: "image/png", bytes: png });
    deepEqual(requestedIds, []);

    deepEqual(await readGameGraphic("club", 188000001, fallback), { type: "image/png", bytes: png });
    deepEqual(await readGameGraphic("face", 188000003, fallback), { type: "image/png", bytes: png });
    equal(await readGameGraphic("face", 188000004, fallback), null);
    deepEqual(requestedIds, [["club", 188000001], ["face", 188000003], ["face", 188000004]]);
  } finally {
    delete process.env.FM_INTEL_GRAPHICS_DIR;
    await rm(sandbox, { recursive: true, force: true });
  }
});
