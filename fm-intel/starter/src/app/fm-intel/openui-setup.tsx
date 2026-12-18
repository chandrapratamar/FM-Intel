"use client";

import { useEffect, useRef, useState } from "react";
import type { FormEvent } from "react";
import styles from "./workspace.module.css";

const endpoint = "/api/fm-intel/setup";

export function OpenUiSetup() {
  const [setup, setSetup] = useState<{ installed: boolean; configured: boolean }>();
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const dialog = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    const controller = new AbortController();
    fetch(endpoint, { signal: controller.signal })
      .then(async (response) => { if (response.ok) setSetup(await response.json()); })
      .catch(() => undefined);
    return () => controller.abort();
  }, []);
  if (!setup?.installed) return null;

  async function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const form = event.currentTarget;
    const key = new FormData(form).get("key");
    setBusy(true);
    setError("");
    try {
      const response = await fetch(endpoint, {
        method: "POST", headers: { "Content-Type": "application/json" }, body: JSON.stringify({ key }),
      });
      if (!response.ok) throw new Error((await response.json()).message ?? "The key could not be saved.");
      form.reset();
      setSetup({ installed: true, configured: true });
      dialog.current?.close();
    } catch (error) {
      setError(error instanceof Error ? error.message : "The key could not be saved.");
    } finally {
      setBusy(false);
    }
  }

  return <>
    <button type="button" className={styles.refresh} onClick={() => { setError(""); dialog.current?.showModal(); }}>
      {setup.configured ? "OpenUI key" : "Set up OpenUI"}
    </button>
    <dialog ref={dialog} className={styles.setupDialog}>
      <form onSubmit={save} onReset={() => setError("")}>
        <h2>OpenUI API key</h2>
        <p>Use your own key to run AI analysis. FM Intel saves it in your Windows user profile.</p>
        <label htmlFor="fm-intel-openui-key">API key</label>
        <input id="fm-intel-openui-key" name="key" type="password" autoComplete="off" required maxLength={512} />
        {error && <p role="alert">{error}</p>}
        <div>
          <button type="button" className={styles.refresh} disabled={busy} onClick={() => dialog.current?.close()}>Cancel</button>
          <button type="submit" className={styles.refresh} disabled={busy}>{busy ? "Saving…" : "Save key"}</button>
        </div>
      </form>
    </dialog>
  </>;
}
