import { ApiError, unwrap } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { cache } from "react";
import { apiFor } from "@/shared/api";
import { isId } from "./is-id";

/** Null when the space is not, or no longer, on the website. Asked once per page, however many parts need it. */
export const findSpace = cache(async (locale: Locale, id: string) => {
  if (!isId(id)) return null;
  try {
    return await unwrap(apiFor(locale).GET("/api/v1/public/units/{id}", { params: { path: { id } }, cache: "no-store" }));
  } catch (error) {
    if (error instanceof ApiError && error.status === 404) return null;
    throw error;
  }
});
