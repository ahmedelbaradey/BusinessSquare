"use client";

import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { PageHeader } from "@bs/ui";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { MembersCard } from "./members/members-card";
import { TenantSummaryCard } from "./tenant-summary-card";
import { useTenant } from "./use-tenant";

export function TenantDetailsPage({ id }: { id: string }) {
  const t = useText();
  const { format } = useLocale();
  const canManage = usePermission(permissions.tenants.manage);
  return (
    <QueryView query={useTenant(id)}>
      {(tenant) => (
        <>
          <PageHeader
            title={format.text({ ar: tenant.nameAr, en: tenant.nameEn })}
            actions={canManage && <LinkButton href={`/tenants/${id}/edit`}>{t("common.edit")}</LinkButton>}
          />
          <TenantSummaryCard tenant={tenant} />
          <MembersCard tenant={tenant} />
        </>
      )}
    </QueryView>
  );
}
