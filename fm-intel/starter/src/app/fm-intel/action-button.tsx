import type { Ref } from "react";
import styles from "./builder.module.css";

export function ActionButton({ label, busy, disabled, onClick, className, ref }: {
  label: string; busy: boolean; disabled: boolean; onClick: () => void; className?: string; ref?: Ref<HTMLButtonElement>;
}) {
  return <button ref={ref} type="button" className={className} disabled={disabled || busy}
    aria-label={label} aria-busy={busy || undefined} onClick={onClick}>
    <span className={styles.actionButtonContent}>
      <span data-busy={busy ? "" : undefined}>{label}</span>
      {busy && <span className={styles.actionSpinner} aria-hidden="true" />}
    </span>
  </button>;
}
