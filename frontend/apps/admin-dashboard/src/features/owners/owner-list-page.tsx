"use client";

import { usePermission, usePermissionIn } from "@bs/auth/client";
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
import { useOwners } from "./use-owners";

export function OwnerListPage() {
  const t = useText();
  const { format } = useLocale();
  const filters = useUrlFilters();
  const canCreate = usePermission(permissions.owners.manage);
  const canManage = usePermissionIn(permissions.owners.manage);
  const query = useOwners({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <SectionHeader
        section="owners"
        subtitle={t("owners.subtitle")}
        actions={canCreate && <LinkButton href="/owners/new" icon="plus">{t("owners.create")}</LinkButton>}
      />
      <Card>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.owners")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                {
                  header: t("form.name"), icon: "key",
                  cell: (x) => {
                    const name = format.text({ ar: x.nameAr, en: x.nameEn });
                    return canManage(x.registeredByOrganizationId) ? <Link href={`/owners/${x.id}/edit`}>{name}</Link> : name;
                  },
                },
                { header: t("form.type"), icon: "unit", cell: (x) => t(`ownerType.${x.type}`) },
                { header: t("session.email"), icon: "mail", cell: (x) => <bdi>{x.email ?? "—"}</bdi> },
                { header: t("form.phone"), icon: "phone", cell: (x) => <bdi>{x.phone ?? "—"}</bdi> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
