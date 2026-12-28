import type { Locale } from "./locale";

export type LocalizedText = { ar: string; en: string };

/** Numbers and dates the way Egyptian readers expect them, with Latin digits in both languages. */
export function createFormatter(locale: Locale) {
  const tag = locale === "ar" ? "ar-EG-u-nu-latn" : "en-GB";
  const number = new Intl.NumberFormat(tag, { maximumFractionDigits: 4 });
  const date = new Intl.DateTimeFormat(tag, { dateStyle: "medium", timeZone: "UTC" });
  const dateTime = new Intl.DateTimeFormat(tag, { dateStyle: "medium", timeStyle: "short" });
  return {
    number: (value: number) => number.format(value),
    percent: (value: number) => `${number.format(value)}%`,
    /** A calendar date such as "2026-01-31", which has no time zone. */
    date: (value: string) => date.format(new Date(`${value}T00:00:00Z`)),
    dateTime: (value: string) => dateTime.format(new Date(value)),
    text: (value: LocalizedText | null | undefined) => (value ? value[locale] || value.en || value.ar : "—"),
  };
}

export type Formatter = ReturnType<typeof createFormatter>;
