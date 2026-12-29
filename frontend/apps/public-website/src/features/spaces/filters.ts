import type { Schemas } from "@bs/api-client";

export const unitTypes = ["ServicedOffice", "PrivateOffice", "MeetingRoom", "DayOffice"] as const satisfies readonly Schemas["UnitType"][];

/** From the first number up to but not including the second, in square meters. */
export const areas = {
  "0-100": { below: 100 },
  "100-200": { from: 100, below: 200 },
  "200-500": { from: 200, below: 500 },
  "500-": { from: 500 },
} as const satisfies Record<string, { from?: number; below?: number }>;

export type Area = keyof typeof areas;
export type SearchParams = Record<string, string | string[] | undefined>;
export type Filters = { page: number; city?: string; type?: Schemas["UnitType"]; area?: Area };

const first = (value: string | string[] | undefined) => (Array.isArray(value) ? value[0] : value);

/** The filters live in the address, so they can be shared and survive going back. Anything unknown in it is ignored. */
export function filtersFrom(params: SearchParams): Filters {
  const area = first(params.area);
  return {
    page: Math.min(Math.max(1, Number.parseInt(first(params.page) ?? "1", 10) || 1), 10_000),
    city: first(params.city)?.slice(0, 100) || undefined,
    type: unitTypes.find((x) => x === first(params.type)),
    area: area && area in areas ? (area as Area) : undefined,
  };
}

/** The address of the list with these filters. */
export function searchFor({ page = 1, ...filters }: Partial<Filters>) {
  const params = new URLSearchParams(Object.entries(filters).flatMap(([name, value]) => (value ? [[name, value]] : [])));
  if (page > 1) params.set("page", String(page));
  return params.size > 0 ? `?${params}` : "";
}
