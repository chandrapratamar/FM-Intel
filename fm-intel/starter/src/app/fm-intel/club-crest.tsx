"use client";

import { useState } from "react";
import Image from "next/image";
import styles from "./club-crest.module.css";

export function ClubCrest({ id, name, size = 30 }: { id?: number | null; name: string; size?: number }) {
  const [failed, setFailed] = useState<number | null>(null);
  return <span className={styles.crest} style={{ width: size, height: size, fontSize: size < 20 ? size * .5 : undefined }} aria-hidden="true">
    {id && id !== failed ? <Image src={"/api/fm-intel/club-logo?id=" + id} alt="" width={size} height={size} unoptimized
      onError={() => setFailed(id)} /> : <span>{name.trim().split(/\s+/).slice(0, 2).map((part) => part[0]).join("").toUpperCase()}</span>}
  </span>;
}
