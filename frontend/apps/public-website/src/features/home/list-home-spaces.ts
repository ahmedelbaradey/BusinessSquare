import { unwrap } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { apiFor } from "@/shared/api";

const count = 6;

/** The first of the large spaces, or of the others (R54). */
export const listHomeSpaces = async (locale: Locale, isLarge: boolean) =>
  (await unwrap(apiFor(locale).GET("/api/v1/public/units", { params: { query: { PageSize: count, IsLarge: isLarge } }, cache: "no-store" }))).items;
