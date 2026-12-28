import { FilterPanel } from "@/shared/filter-panel";
import { FilterSelect } from "@/shared/filter-select";
import { SearchBox } from "@/shared/search-box";
import { SearchableSelect } from "@/shared/searchable-select";
import { useText } from "@/shared/use-text";
import type { useUrlFilters } from "@/shared/use-url-filters";
import { usePropertyOptions } from "@/features/properties/use-property-options";
import { availabilityStatuses, commercialStatuses, physicalStatuses, publicationStatuses, unitTypes } from "./unit-values";

export function UnitFilters({ filters }: { filters: ReturnType<typeof useUrlFilters> }) {
  const t = useText();
  const selects = [
    { name: "type", icon: "unit", label: t("form.type"), options: unitTypes.map((x) => ({ value: x, label: t(`unitType.${x}`) })) },
    { name: "physical", icon: "wrench", label: t("units.physicalStatus"), options: physicalStatuses.map((x) => ({ value: x, label: t(`physicalStatus.${x}`) })) },
    { name: "availability", icon: "calendar", label: t("units.availabilityStatus"), options: availabilityStatuses.map((x) => ({ value: x, label: t(`availabilityStatus.${x}`) })) },
    { name: "commercial", icon: "tag", label: t("units.commercialStatus"), options: commercialStatuses.map((x) => ({ value: x, label: t(`commercialStatus.${x}`) })) },
    { name: "publication", icon: "globe", label: t("units.publicationStatus"), options: publicationStatuses.map((x) => ({ value: x, label: t(`publicationStatus.${x}`) })) },
  ] as const;
  return (
    <FilterPanel>
      <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
      <SearchableSelect
        icon="building"
        label={t("units.property")}
        value={filters.get("property")}
        onChange={(x) => filters.update("property", x)}
        useOptions={usePropertyOptions}
        placeholder={t("common.all")}
      />
      {selects.map((x) => (
        <FilterSelect key={x.name} icon={x.icon} label={x.label} value={filters.get(x.name)} options={x.options} onChange={(value) => filters.update(x.name, value)} />
      ))}
    </FilterPanel>
  );
}
