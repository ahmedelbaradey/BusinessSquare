"use client";

import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { MembersCard } from "./members/members-card";
import { TenantSummaryCard } from "./tenant-summary-card";
import { useTenant } from "./use-tenant";

export function TenantDetailsPage({ id }: { id: string }) {
  const t = useText();
  const { format } = useLocale();
  const canManage = usePermissionIn(permissions.tenants.manage);
  const canSeeMembers = usePermissionIn(permissions.portalUsers.view);
  return (
    <QueryView query={useTenant(id)}>
      {(tenant) => (
        <>
          <SectionHeader
            section="tenants"
            title={format.text({ ar: tenant.nameAr, en: tenant.nameEn })}
            actions={canManage(tenant.servicingOrganizationId) && <LinkButton href={`/tenants/${id}/edit`} icon="edit">{t("common.edit")}</LinkButton>}
          />
          <TenantSummaryCard tenant={tenant} />
          {canSeeMembers(tenant.servicingOrganizationId) && <MembersCard tenant={tenant} />}
        </>
      )}
    </QueryView>
  );
}
