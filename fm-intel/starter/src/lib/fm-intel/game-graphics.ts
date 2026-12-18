import { execFile } from "node:child_process";
import { readFile, readdir, realpath, stat } from "node:fs/promises";
import { homedir } from "node:os";
import { dirname, extname, isAbsolute, join, relative, resolve, sep } from "node:path";
import { promisify } from "node:util";

type Graphic = { root: string; path: string };
type GraphicKind = "club" | "face";
type GraphicIndex = Record<GraphicKind, Map<number, Graphic[]>>;
type GraphicFile = { type: string; bytes: Buffer };

const packPath = ["Sports Interactive", "Football Manager 27", "graphics"];
const imageTypes = new Map([[".png", "image/png"], [".jpg", "image/jpeg"], [".jpeg", "image/jpeg"], [".webp", "image/webp"]]);
const pngSignature = Buffer.from([137, 80, 78, 71, 13, 10, 26, 10]);
const runReader = promisify(execFile);

function within(root: string, path: string) {
  const offset = relative(root, path);
  return !isAbsolute(offset) && offset !== ".." && !offset.startsWith(".." + sep);
}

export function* parseGraphicMappings(xml: string) {
  for (const record of xml.replace(/<!--[\s\S]*?-->/g, "").matchAll(/<record\b[^>]*>/g)) {
    const props = new Map(Array.from(record[0].matchAll(/\b(from|to)\s*=\s*(["'])(.*?)\2/g),
      ([, key, , value]) => [key, value]));
    const target = props.get("to") ?? "";
    const club = /^graphics\/pictures\/club\/([1-9]\d*)\/logo$/i.exec(target);
    const face = /^graphics\/pictures\/person\/([1-9]\d*)\/portrait$/i.exec(target);
    const file = props.get("from")?.replaceAll("\\", "/").replaceAll("&amp;", "&");
    if ((!club && !face) || !file || isAbsolute(file) || /[:\u0000]/.test(file)) continue;
    const id = Number((club ?? face)?.[1]);
    if (Number.isSafeInteger(id) && id <= 0xffffffff) {
      const kind: GraphicKind = club ? "club" : "face";
      yield { kind, id, file };
    }
  }
}

async function indexPacks(): Promise<GraphicIndex> {
  const home = homedir();
  const folders = [
    process.env.FM_INTEL_GRAPHICS_DIR,
    process.env.OneDrive && join(process.env.OneDrive, "Documents", ...packPath),
    join(home, "Documents", ...packPath),
    join(home, "OneDrive", "Documents", ...packPath),
  ];
  const roots = new Set<string>();
  for (const folder of folders) {
    if (!folder) continue;
    const path = await realpath(folder).catch(() => null);
    if (path) roots.add(path);
  }

  const index: GraphicIndex = { club: new Map(), face: new Map() };
  for (const root of roots) {
    const dirs = [root];
    while (dirs.length) {
      const directory = dirs.pop()!;
      const entries = await readdir(directory, { withFileTypes: true }).catch(() => []);
      for (const entry of entries) {
        if (entry.isDirectory()) dirs.push(join(directory, entry.name));
        if (!entry.isFile() || entry.name.toLowerCase() !== "config.xml") continue;
        const config = join(directory, entry.name);
        const info = await stat(config).catch(() => null);
        if (!info || info.size > 64 * 1024 * 1024) continue;
        const xml = await readFile(config, "utf8").catch(() => "");
        for (const { kind, id, file } of parseGraphicMappings(xml)) {
          const path = resolve(dirname(config), file);
          if (!within(root, path)) continue;
          const paths = index[kind].get(id) ?? [];
          paths.push({ root, path });
          index[kind].set(id, paths);
        }
      }
    }
  }
  return index;
}

let cachedIndex: { expires: number; value: Promise<GraphicIndex> } | undefined;

async function readPackGraphic(kind: GraphicKind, id: number) {
  if (!cachedIndex || cachedIndex.expires < Date.now()) {
    cachedIndex = { expires: Date.now() + 5 * 60_000, value: indexPacks() };
  }
  const definitions = (await cachedIndex.value)[kind].get(id) ?? [];
  for (const { root, path } of definitions) {
    const files = imageTypes.has(extname(path).toLowerCase()) ? [path] : [...imageTypes.keys()].map((ext) => path + ext);
    for (const file of files) {
      const actual = await realpath(file).catch(() => null);
      if (!actual || !within(root, actual)) continue;
      const type = imageTypes.get(extname(actual).toLowerCase());
      const info = await stat(actual).catch(() => null);
      if (!type || !info?.isFile() || info.size > 2 * 1024 * 1024) continue;
      const bytes = await readFile(actual).catch(() => null);
      if (bytes) return { type, bytes };
    }
  }
  return null;
}

async function gameCatalogDirectory() {
  const gameFolders = [
    process.env.FM_INTEL_GAME_DIR,
    process.env["ProgramFiles(x86)"] && join(process.env["ProgramFiles(x86)"], "Steam", "steamapps", "common", "Football Manager 27"),
    process.env.SystemDrive && join(process.env.SystemDrive + sep, "Football Manager 27"),
  ];
  for (const folder of gameFolders) {
    if (!folder) continue;
    const directory = join(folder, "fm_Data", "StreamingAssets", "AddrData");
    const catalog = await stat(join(directory, "catalog_info.bin")).catch(() => null);
    if (catalog?.isFile()) return directory;
  }
  return null;
}

async function readBundledGraphic(kind: GraphicKind, id: number): Promise<GraphicFile | null> {
  const directory = await gameCatalogDirectory();
  if (!directory) return null;

  // Decode on demand in a separate process using the local catalog, artwork type, and FM ID.
  const reader = process.env.FM_INTEL_BUNDLED_LOGO_READER ?? resolve(process.cwd(),
    "..", "..", ".artifacts", "fmintel-bundled-logos", "target", "release", "fm-intel-bundled-logos.exe");
  try {
    const args = kind === "club" ? [directory, String(id)] : [directory, String(id), kind];
    const { stdout: bytes } = await runReader(reader, args,
      { encoding: "buffer", windowsHide: true, timeout: 5000, maxBuffer: 2 * 1024 * 1024 });
    if (bytes.length <= pngSignature.length || !bytes.subarray(0, pngSignature.length).equals(pngSignature)) return null;
    return { type: "image/png", bytes };
  } catch {
    return null;
  }
}

export async function readGameGraphic(kind: GraphicKind, id: number, fallback = readBundledGraphic) {
  return await readPackGraphic(kind, id) ?? await fallback(kind, id);
}

export async function serveGameGraphic(request: Request, kind: GraphicKind) {
  const value = new URL(request.url).searchParams.get("id");
  const id = Number(value);
  if (!value || !/^[1-9]\d*$/.test(value) || !Number.isSafeInteger(id) || id > 0xffffffff) {
    return new Response(null, { status: 400 });
  }
  const graphic = await readGameGraphic(kind, id);
  if (!graphic) return new Response(null, { status: 404, headers: { "Cache-Control": "private, max-age=30" } });
  return new Response(new Uint8Array(graphic.bytes), {
    headers: { "Content-Type": graphic.type, "Cache-Control": "private, max-age=300", "X-Content-Type-Options": "nosniff" },
  });
}
