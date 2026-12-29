import { Field, Input } from "@bs/ui";
import { useEffect, useEffectEvent, useRef, useState } from "react";
import { useText } from "./use-text";

const typingPauseMs = 300;

export function SearchBox({ value, onChange }: { value: string; onChange: (value: string) => void }) {
  const t = useText();
  const [typed, setTyped] = useState(value);
  const timer = useRef<ReturnType<typeof setTimeout>>(undefined);
  const report = () => {
    clearTimeout(timer.current);
    if (typed.trim() !== value) onChange(typed.trim());
  };
  const reportAfterPause = useEffectEvent(report);
  useEffect(() => {
    timer.current = setTimeout(() => reportAfterPause(), typingPauseMs);
    return () => clearTimeout(timer.current);
  }, [typed]);
  return (
    <Field label={t("common.search")} icon="search">
      {/* Reported on leaving the box too: a search that runs after a click on a result would cancel that click. */}
      <Input type="search" maxLength={100} value={typed} onChange={(e) => setTyped(e.target.value)} onBlur={report} />
    </Field>
  );
}
