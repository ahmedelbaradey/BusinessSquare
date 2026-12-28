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
    { name: "type", label: t("form.type"), options: unitTypes.map((x) => ({ value: x, label: t(`unitType.${x}`) })) },
    { name: "physical", label: t("units.physicalStatus"), options: physicalStatuses.map((x) => ({ value: x, label: t(`physicalStatus.${x}`) })) },
    { name: "availability", label: t("units.availabilityStatus"), options: availabilityStatuses.map((x) => ({ value: x, label: t(`availabilityStatus.${x}`) })) },
    { name: "commercial", label: t("units.commercialStatus"), options: commercialStatuses.map((x) => ({ value: x, label: t(`commercialStatus.${x}`) })) },
    { name: "publication", label: t("units.publicationStatus"), options: publicationStatuses.map((x) => ({ value: x, label: t(`publicationStatus.${x}`) })) },
  ];
  return (
    <div className="filters">
      <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
      <SearchableSelect
        label={t("units.property")}
        value={filters.get("property")}
        onChange={(x) => filters.update("property", x)}
        useOptions={usePropertyOptions}
        placeholder={t("common.all")}
      />
      {selects.map((x) => (
        <FilterSelect key={x.name} label={x.label} value={filters.get(x.name)} options={x.options} onChange={(value) => filters.update(x.name, value)} />
      ))}
    </div>
  );
}
