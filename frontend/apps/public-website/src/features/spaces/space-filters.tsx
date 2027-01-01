"use client";

import { Field, Select } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { ActiveFilters } from "./active-filters";
import { areaSteps, deliveryLevels, unitTypes, type Filters } from "./filters";
import { useChosenFilters } from "./use-chosen-filters";

type Props = { filters: Filters; cities: string[] };

/** Every choice applies at once. */
export function SpaceFilters({ filters, cities }: Props) {
  const t = useText();
  const { chosen, choose } = useChosenFilters(filters);
  const { city, type, level, area } = chosen;
  const chooseFrom = (name: keyof Filters) => (event: { target: { value: string } }) => choose(name, event.target.value);
  // A city can lose its last space while its filter is still in the address.
  const known = city && !cities.some((x) => x.toLowerCase() === city.toLowerCase()) ? [...cities, city] : cities;
  const chosenCity = known.find((x) => x.toLowerCase() === city?.toLowerCase()) ?? "";
  return (
    <>
      <div className="space-filters">
        <Field label={t("filter.city")} icon="map">
          <Select value={chosenCity} placeholder={t("filter.allCities")} options={known.map((x) => ({ value: x, label: x }))} onChange={chooseFrom("city")} />
        </Field>
        <Field label={t("filter.type")} icon="door">
          <Select value={type ?? ""} placeholder={t("filter.anyType")} options={unitTypes.map((x) => ({ value: x, label: t(`unitType.${x}`) }))} onChange={chooseFrom("type")} />
        </Field>
        <Field label={t("filter.level")} icon="key">
          <Select value={level ?? ""} placeholder={t("filter.anyLevel")} options={deliveryLevels.map((x) => ({ value: x, label: t(`deliveryLevel.${x}`) }))} onChange={chooseFrom("level")} />
        </Field>
        <Field label={t("filter.area")} icon="size">
          <Select value={area ?? ""} placeholder={t("filter.anyArea")} options={areaSteps.map((x) => ({ value: x, label: t(`area.${x}`) }))} onChange={chooseFrom("area")} />
        </Field>
      </div>
      <ActiveFilters filters={chosen} onRemove={(name) => choose(name, undefined)} />
    </>
  );
}
