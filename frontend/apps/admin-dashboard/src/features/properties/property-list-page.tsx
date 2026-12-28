"use client";

import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Badge, Card, PageHeader } from "@bs/ui";
import Link from "next/link";
import { FilterSelect } from "@/shared/filter-select";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { operatingModels } from "./operating-models";
import { useProperties } from "./use-properties";

export function PropertyListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const operatingModel = filters.oneOf("model", operatingModels);
  const query = useProperties({ page: filters.page, search: filters.get("search"), operatingModel });
  return (
    <>
      <PageHeader
        title={t("nav.properties")}
        actions={usePermission(permissions.properties.create) && <LinkButton href="/properties/new">{t("properties.create")}</LinkButton>}
      />
      <Card>
        <div className="filters">
          <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
          <FilterSelect
            label={t("properties.operatingModel")}
            value={operatingModel ?? ""}
            options={operatingModels.map((x) => ({ value: x, label: t(`operatingModel.${x}`) }))}
            onChange={(x) => filters.update("model", x)}
          />
        </div>
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.properties")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                { header: t("form.name"), cell: (x) => <Link href={`/properties/${x.id}`}>{format.text({ ar: x.nameAr, en: x.nameEn })}</Link> },
                { header: t("form.code.label"), cell: (x) => <bdi>{x.code}</bdi> },
                { header: t("properties.city"), cell: (x) => x.city },
                { header: t("properties.operatingModel"), cell: (x) => t(`operatingModel.${x.operatingModel}`) },
                { header: t("properties.buildings"), numeric: true, cell: (x) => format.number(x.buildingCount) },
                { header: t("common.status"), cell: (x) => <Badge tone={x.isActive ? "good" : "neutral"}>{t(x.isActive ? "common.active" : "common.inactive")}</Badge> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
