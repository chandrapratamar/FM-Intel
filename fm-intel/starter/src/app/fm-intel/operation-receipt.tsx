"use client";

import { useEffect, useRef } from "react";
import type { ReactNode } from "react";
import type { OperationStatus } from "@/lib/fm-intel/operation-outcome";
import styles from "./operation-receipt.module.css";

export type ReceiptFact = { label: string; value: string };

const statusLabels = { verified: "Verified", partial: "Partial", unverified: "Unverified" };

export function OperationReceipt({ status, title, destination, facts, message, summaryContent, detailLabel, focus = false, children }: {
  status: OperationStatus; title: string; destination?: string; facts?: ReceiptFact[];
  message?: string; summaryContent?: ReactNode; detailLabel?: string; focus?: boolean; children?: ReactNode;
}) {
  const heading = useRef<HTMLHeadingElement>(null);
  useEffect(() => {
    if (focus) heading.current?.focus();
  }, [focus, title]);

  return <section className={styles.receipt} data-status={status}>
    <div className={styles.summary} role="status">
      <span className={styles.icon} aria-hidden="true">{status === "verified" ? "✓" : "!"}</span>
      <div className={styles.copy}>
        <div className={styles.heading}>
          <h3 ref={heading} tabIndex={focus ? -1 : undefined}>{title}</h3>
          <span className={styles.badge}>{statusLabels[status]}</span>
        </div>
        {destination && <p>{destination}</p>}
        {facts?.length ? <dl className={styles.facts}>
          {facts.map(({ label, value }) => <div key={label}><dt>{label}</dt><dd>{value}</dd></div>)}
        </dl> : null}
        {message && <p className={styles.message}>{message}</p>}
        {summaryContent}
      </div>
    </div>
    {children && <details className={styles.details}>
      <summary>{detailLabel ?? "View details"}</summary>
      <div className={styles.log}>{children}</div>
    </details>}
  </section>;
}
