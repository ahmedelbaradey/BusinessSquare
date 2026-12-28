export const locales = ["ar", "en"] as const;
export type Locale = (typeof locales)[number];

export const defaultLocale: Locale = "ar";
export const localeCookie = "bs_locale";

export const toLocale = (value: string | undefined): Locale => locales.find((x) => x === value) ?? defaultLocale;
export const directionOf = (locale: Locale) => (locale === "ar" ? "rtl" : "ltr");
