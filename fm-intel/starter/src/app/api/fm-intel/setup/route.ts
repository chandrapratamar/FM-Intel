import { keyFile, saveOpenUiKey, savedOpenUiKey } from "@/lib/fm-intel/openui-key";
import { z } from "zod/v4";

export const dynamic = "force-dynamic";
const localOrigins = ["http://127.0.0.1:3190", "http://localhost:3190"];
const input = z.strictObject({ key: z.string().trim().min(8).max(512).regex(/^\S+$/) });

export async function GET() {
  const installed = Boolean(keyFile());
  return Response.json({ installed, configured: installed && Boolean(await savedOpenUiKey()) });
}

export async function POST(request: Request) {
  const path = keyFile();
  if (!path || !localOrigins.includes(request.headers.get("origin") ?? "")) {
    return new Response(null, { status: 403 });
  }
  const result = input.safeParse(await request.json().catch(() => null));
  if (!result.success) return Response.json({ message: "Enter a valid OpenUI API key." }, { status: 400 });
  try {
    await saveOpenUiKey(path, result.data.key);
  } catch {
    return Response.json({ message: "Could not save the key under your Windows user profile." }, { status: 500 });
  }
  return Response.json({ configured: true });
}
