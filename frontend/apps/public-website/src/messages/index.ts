import type { Locale } from "@bs/localization";
import { ar } from "./ar";
import { en } from "./en";

export type MessageKey = keyof typeof en;

const byLocale: Record<Locale, Record<MessageKey, string>> = { ar, en };

export const messagesFor = (locale: Locale) => byLocale[locale];
