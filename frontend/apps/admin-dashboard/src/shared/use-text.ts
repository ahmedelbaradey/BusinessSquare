import { createTranslator, useLocale } from "@bs/localization";
import { useMemo } from "react";
import { messagesFor } from "@/messages";

export function useText() {
  const { locale } = useLocale();
  return useMemo(() => createTranslator(messagesFor(locale)), [locale]);
}

export type Text = ReturnType<typeof useText>;
