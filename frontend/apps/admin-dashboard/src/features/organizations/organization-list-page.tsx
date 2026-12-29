"use client";

import { usePermission, usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Badge, Card } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { useOrganizations } from "./use-organizations";

export function OrganizationListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const canCreate = usePermission(permissions.organizations.manage);
  const canManage = usePermissionIn(permissions.organizations.manage);
  const query = useOrganizations({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <SectionHeader
        section="organizations"
        subtitle={t("organizations.subtitle")}
        actions={canCreate && <LinkButton href="/organizations/new" icon="plus">{t("organizations.create")}</LinkButton>}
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
                  header: t("form.name"), icon: "case",
                  cell: (x) => {
                    const name = format.text({ ar: x.nameAr, en: x.nameEn });
                    return canManage(x.id) ? <Link href={`/organizations/${x.id}/edit`}>{name}</Link> : name;
                  },
                },
                { header: t("form.code.label"), icon: "hash", cell: (x) => <bdi>{x.code}</bdi> },
                { header: t("form.type"), icon: "unit", cell: (x) => t(`organizationType.${x.type}`) },
                { header: t("common.status"), icon: "flag", cell: (x) => <Badge tone={x.isActive ? "good" : "neutral"}>{t(x.isActive ? "common.active" : "common.inactive")}</Badge> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
