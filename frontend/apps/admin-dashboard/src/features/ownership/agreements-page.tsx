"use client";

import { Card } from "@bs/ui";
import { usePropertyNameOptions } from "@/features/properties/use-property-name-options";
import { SearchableSelect } from "@/shared/searchable-select";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { AgreementList } from "./agreement-list";
import { PropertyAgreements } from "./property-agreements";

export function AgreementsPage() {
  const t = useText();
  const filters = useUrlFilters();
  const propertyId = filters.get("property");
  return (
    <>
      <SectionHeader section="agreements" subtitle={t("agreements.subtitle")} />
      <Card>
        <SearchableSelect
          icon="building"
          label={t("units.property")}
          value={propertyId}
          onChange={(x) => filters.update("property", x)}
          useOptions={usePropertyNameOptions}
          placeholder={t("common.all")}
        />
      </Card>
      {propertyId ? <PropertyAgreements propertyId={propertyId} /> : <AgreementList filters={filters} />}
    </>
  );
}
