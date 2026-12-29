"use client";

import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Card } from "@bs/ui";
import Link from "next/link";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { TenantStatusBadge } from "./tenant-status-badge";
import { useTenants } from "./use-tenants";

export function TenantListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const canManage = usePermission(permissions.tenants.manage);
  const query = useTenants({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <SectionHeader
        section="tenants"
        subtitle={t("tenants.subtitle")}
        actions={canManage && <LinkButton href="/tenants/new" icon="plus">{t("tenants.create")}</LinkButton>}
      />
      <Card>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.tenants")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                { header: t("form.name"), icon: "users", cell: (x) => <Link href={`/tenants/${x.id}`}>{format.text({ ar: x.nameAr, en: x.nameEn })}</Link> },
                { header: t("tenants.contactEmail"), icon: "mail", cell: (x) => <bdi>{x.contactEmail ?? "—"}</bdi> },
                { header: t("tenants.contactPhone"), icon: "phone", cell: (x) => <bdi>{x.contactPhone ?? "—"}</bdi> },
                { header: t("common.status"), icon: "flag", cell: (x) => <TenantStatusBadge status={x.status} /> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
