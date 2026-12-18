"use client";

import { useState } from "react";
import Image from "next/image";
import styles from "./player-face.module.css";

export function PlayerFace({ id, name }: { id?: number | null; name: string }) {
  const [failedId, setFailedId] = useState<number | null>(null);
  return <span className={styles.face} aria-hidden="true">
    {!id || id === failedId ? name.trim().split(/\s+/).slice(0, 2).map((word) => word[0]).join("").toUpperCase()
      : <Image src={"/api/fm-intel/player-face?id=" + id} alt="" width={24} height={24}
        unoptimized onError={() => setFailedId(id)} />}
  </span>;
}
