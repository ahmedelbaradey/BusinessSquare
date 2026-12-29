"use client";

import { useCurrentUser } from "@bs/auth/client";
import { Card } from "@bs/ui";
import Link from "next/link";
import { useRoleName } from "@/features/roles/use-role-name";
import { LinkButton } from "@/shared/link-button";
import { PagedTable } from "@/shared/paged-table";
import { QueryView } from "@/shared/query-view";
import { SearchBox } from "@/shared/search-box";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { useUrlFilters } from "@/shared/use-url-filters";
import { AccountStatusBadge } from "./account-status-badge";
import { useUsers } from "./use-users";

export function UserListPage() {
  const t = useText();
  const roleName = useRoleName();
  const { isSuperAdmin } = useCurrentUser();
  const filters = useUrlFilters();
  const query = useUsers({ page: filters.page, search: filters.get("search") });
  return (
    <>
      <SectionHeader section="users" subtitle={t("users.subtitle")} actions={isSuperAdmin && <LinkButton href="/users/new" icon="adduser">{t("users.create")}</LinkButton>} />
      <Card>
        <SearchBox value={filters.get("search")} onChange={(x) => filters.update("search", x)} />
        <QueryView query={query}>
          {(data) => (
            <PagedTable
              caption={t("nav.users")}
              data={data}
              rowKey={(x) => x.id}
              onPage={(x) => filters.update("page", String(x))}
              columns={[
                { header: t("form.name"), icon: "user", cell: (x) => <Link href={`/users/${x.id}`}>{x.fullName}</Link> },
                { header: t("session.email"), icon: "mail", cell: (x) => <bdi>{x.email}</bdi> },
                { header: t("users.roles"), icon: "shield", cell: (x) => x.roles.map(roleName).join(t("common.listSeparator")) },
                { header: t("common.status"), icon: "flag", cell: (x) => <AccountStatusBadge status={x.accountStatus} /> },
              ]}
            />
          )}
        </QueryView>
      </Card>
    </>
  );
}
