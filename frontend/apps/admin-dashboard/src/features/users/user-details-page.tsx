"use client";

import { useCurrentUser } from "@bs/auth/client";
import { PageHeader } from "@bs/ui";
import { LinkButton } from "@/shared/link-button";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { useUser } from "./use-user";
import { UserOrganizationsCard } from "./user-organizations-card";
import { UserRolesCard } from "./user-roles-card";
import { UserStatusButton } from "./user-status-button";
import { UserSummaryCard } from "./user-summary-card";

export function UserDetailsPage({ id }: { id: string }) {
  const t = useText();
  const me = useCurrentUser();
  return (
    <QueryView query={useUser(id)}>
      {(user) => (
        <>
          <PageHeader
            title={user.fullName}
            subtitle={<bdi>{user.email}</bdi>}
            actions={
              <>
                <LinkButton href={`/users/${id}/edit`}>{t("common.edit")}</LinkButton>
                {id !== me.id && <UserStatusButton user={user} />}
              </>
            }
          />
          <UserSummaryCard user={user} />
          <UserRolesCard user={user} />
          <UserOrganizationsCard user={user} />
        </>
      )}
    </QueryView>
  );
}
