import { Field, Input } from "@bs/ui";
import { useEffect, useEffectEvent, useState } from "react";
import { useText } from "./use-text";

const typingPauseMs = 300;

export function SearchBox({ value, onChange }: { value: string; onChange: (value: string) => void }) {
  const t = useText();
  const [typed, setTyped] = useState(value);
  const report = useEffectEvent((text: string) => {
    if (text !== value) onChange(text);
  });
  useEffect(() => {
    const timer = setTimeout(() => report(typed.trim()), typingPauseMs);
    return () => clearTimeout(timer);
  }, [typed]);
  return (
    <Field label={t("common.search")} icon="search">
      <Input type="search" maxLength={100} value={typed} onChange={(e) => setTyped(e.target.value)} />
    </Field>
  );
}
