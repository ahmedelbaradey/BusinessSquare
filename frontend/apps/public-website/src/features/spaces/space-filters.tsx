"use client";

import { Field, Select } from "@bs/ui";
import { usePathname, useRouter } from "next/navigation";
import { useText } from "@/shared/use-text";
import { areas, searchFor, unitTypes, type Filters } from "./filters";

type Props = { filters: Filters; cities: string[] };

/** Every choice applies at once. */
export function SpaceFilters({ filters, cities }: Props) {
  const t = useText();
  const router = useRouter();
  const pathname = usePathname();
  const choose = (name: keyof Filters) => (event: { target: { value: string } }) =>
    router.push(pathname + searchFor({ ...filters, page: 1, [name]: event.target.value }), { scroll: false });
  // A city can lose its last space while its filter is still in the address.
  const known = filters.city && !cities.some((x) => x.toLowerCase() === filters.city!.toLowerCase()) ? [...cities, filters.city] : cities;
  const chosen = known.find((x) => x.toLowerCase() === filters.city?.toLowerCase()) ?? "";
  return (
    <div className="space-filters">
      <Field label={t("filter.city")} icon="map">
        <Select value={chosen} placeholder={t("filter.allCities")} options={known.map((x) => ({ value: x, label: x }))} onChange={choose("city")} />
      </Field>
      <Field label={t("filter.type")} icon="door">
        <Select value={filters.type ?? ""} placeholder={t("filter.anyType")} options={unitTypes.map((x) => ({ value: x, label: t(`unitType.${x}`) }))} onChange={choose("type")} />
      </Field>
      <Field label={t("filter.area")} icon="size">
        <Select value={filters.area ?? ""} placeholder={t("filter.anyArea")} options={(Object.keys(areas) as (keyof typeof areas)[]).map((x) => ({ value: x, label: t(`area.${x}`) }))} onChange={choose("area")} />
      </Field>
    </div>
  );
}
