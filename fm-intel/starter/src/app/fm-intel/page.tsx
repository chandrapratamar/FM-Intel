import type { Metadata } from "next";
import { FmIntelWorkspace } from "./workspace";

export const metadata: Metadata = { title: "FM Intel" };

export default function FmIntelPage() {
  return <FmIntelWorkspace />;
}
