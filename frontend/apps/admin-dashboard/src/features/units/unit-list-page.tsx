"use client";

import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Badge, Card } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { UnitFilters } from "./unit-filters";
import { availabilityTone, commercialTone, physicalTone, publicationTone } from "./unit-status-tones";
import { availabilityStatuses, commercialStatuses, physicalStatuses, publicationStatuses, unitTypes } from "./unit-values";
import { useUnits } from "./use-units";

export function UnitListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const query = useUnits({
    page: filters.page,
    search: filters.get("search"),
    propertyId: filters.get("property"),
    type: filters.oneOf("type", unitTypes),
    physicalStatus: filters.oneOf("physical", physicalStatuses),
    availabilityStatus: filters.oneOf("availability", availabilityStatuses),
    commercialStatus: filters.oneOf("commercial", commercialStatuses),
    publicationStatus: filters.oneOf("publication", publicationStatuses),
  });
  return (
    <>
      <SectionHeader
        section="units"
        actions={usePermission(permissions.units.create) && <LinkButton href="/units/new" icon="plus">{t("units.create")}</LinkButton>}
      />
      <Card>
        <UnitFilters filters={filters} />
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.units")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                { header: t("form.code.label"), icon: "hash", cell: (x) => <Link href={`/units/${x.id}`}><bdi>{x.code}</bdi></Link> },
                { header: t("units.property"), icon: "building", cell: (x) => format.text(x.location?.property) },
                { header: t("form.type"), icon: "unit", cell: (x) => t(`unitType.${x.type}`) },
                { header: t("units.area"), icon: "size", numeric: true, cell: (x) => format.number(x.areaSqm) },
                { header: t("units.physicalStatus"), icon: "wrench", cell: (x) => <Badge tone={physicalTone[x.physicalStatus]}>{t(`physicalStatus.${x.physicalStatus}`)}</Badge> },
                { header: t("units.availabilityStatus"), icon: "calendar", cell: (x) => <Badge tone={availabilityTone[x.availabilityStatus]}>{t(`availabilityStatus.${x.availabilityStatus}`)}</Badge> },
                { header: t("units.commercialStatus"), icon: "tag", cell: (x) => <Badge tone={commercialTone[x.commercialStatus]}>{t(`commercialStatus.${x.commercialStatus}`)}</Badge> },
                { header: t("units.publicationStatus"), icon: "globe", cell: (x) => <Badge tone={publicationTone[x.publicationStatus]}>{t(`publicationStatus.${x.publicationStatus}`)}</Badge> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
