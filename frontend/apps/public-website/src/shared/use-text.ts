import { useLocale } from "@bs/localization";
import { useMemo } from "react";
import { textFor } from "./text";

export function useText() {
  const { locale } = useLocale();
  return useMemo(() => textFor(locale), [locale]);
}
