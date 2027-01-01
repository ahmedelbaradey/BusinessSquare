import { unwrap } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { apiFor } from "@/shared/api";
import { areas, type Filters } from "./filters";

const pageSize = 12;

export function listSpaces(locale: Locale, { page, city, type, level, area }: Filters) {
  const size: { from?: number; below?: number } = area ? areas[area] : {};
  const query = { Page: page, PageSize: pageSize, City: city, Type: type, DeliveryLevel: level, AreaFrom: size.from, AreaBelow: size.below };
  return unwrap(apiFor(locale).GET("/api/v1/public/units", { params: { query }, cache: "no-store" }));
}
