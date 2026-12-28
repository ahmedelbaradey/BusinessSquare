"use client";

import { createContext, useContext, useMemo, type ReactNode } from "react";
import { createFormatter, type Formatter } from "./formatter";
import type { Locale } from "./locale";

type LocaleContextValue = { locale: Locale; format: Formatter };

const LocaleContext = createContext<LocaleContextValue | null>(null);

export function LocaleProvider({ locale, children }: { locale: Locale; children: ReactNode }) {
  const value = useMemo(() => ({ locale, format: createFormatter(locale) }), [locale]);
  return <LocaleContext value={value}>{children}</LocaleContext>;
}

export function useLocale() {
  const value = useContext(LocaleContext);
  if (!value) throw new Error("useLocale must be used inside LocaleProvider");
  return value;
}
