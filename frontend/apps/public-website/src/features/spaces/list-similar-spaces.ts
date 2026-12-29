import { unwrap } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { apiFor } from "@/shared/api";
import { isId } from "./is-id";

const count = 3;

/** Works for a space that is no longer on the website as well (R03). */
export const listSimilarSpaces = async (locale: Locale, id: string) =>
  (await unwrap(apiFor(locale).GET("/api/v1/public/units", { params: { query: { PageSize: count, SimilarTo: isId(id) ? id : undefined } }, cache: "no-store" }))).items;
