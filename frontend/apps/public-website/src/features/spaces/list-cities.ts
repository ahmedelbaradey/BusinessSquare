import { unwrap } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { apiFor } from "@/shared/api";

export const listCities = (locale: Locale) => unwrap(apiFor(locale).GET("/api/v1/public/cities", { cache: "no-store" }));
