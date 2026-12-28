"use client";

import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Badge, Card, PageHeader } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { useOrganizations } from "./use-organizations";

export function OrganizationListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const canManage = usePermission(permissions.organizations.manage);
  const query = useOrganizations({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <PageHeader
        title={t("nav.organizations")}
        subtitle={t("organizations.subtitle")}
        actions={canManage && <LinkButton href="/organizations/new">{t("organizations.create")}</LinkButton>}
      />
      <Card>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.organizations")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                {
                  header: t("form.name"),
                  cell: (x) => {
                    const name = format.text({ ar: x.nameAr, en: x.nameEn });
                    return canManage ? <Link href={`/organizations/${x.id}/edit`}>{name}</Link> : name;
                  },
                },
                { header: t("form.code.label"), cell: (x) => <bdi>{x.code}</bdi> },
                { header: t("form.type"), cell: (x) => t(`organizationType.${x.type}`) },
                { header: t("common.status"), cell: (x) => <Badge tone={x.isActive ? "good" : "neutral"}>{t(x.isActive ? "common.active" : "common.inactive")}</Badge> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
