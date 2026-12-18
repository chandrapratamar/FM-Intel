import { randomUUID } from "node:crypto";
import { mkdir, readFile, rename, rm, writeFile } from "node:fs/promises";
import { dirname } from "node:path";

export function keyFile() {
  return process.env.FM_INTEL_OPENUI_KEY_FILE;
}

export async function savedOpenUiKey() {
  const path = keyFile();
  if (!path) return undefined;
  try {
    return (await readFile(path, "utf8")).trim() || undefined;
  } catch (error) {
    if ((error as NodeJS.ErrnoException).code === "ENOENT") return undefined;
    throw error;
  }
}

export async function requireOpenUiKey() {
  const key = keyFile() ? await savedOpenUiKey() : process.env.THESYS_API_KEY;
  if (!key) throw new Error("Add your OpenUI API key in the FM Intel header before running an analysis.");
  return key;
}

export async function saveOpenUiKey(path: string, key: string) {
  await mkdir(dirname(path), { recursive: true });
  const temp = path + "." + randomUUID();
  try {
    await writeFile(temp, key + "\n", { mode: 0o600, flag: "wx" });
    await rename(temp, path);
  } finally {
    await rm(temp, { force: true });
  }
}
