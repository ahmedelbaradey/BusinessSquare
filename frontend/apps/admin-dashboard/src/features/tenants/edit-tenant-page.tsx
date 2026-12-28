"use client";

import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { TenantForm } from "./tenant-form";
import { useTenant } from "./use-tenant";
import { useUpdateTenant } from "./use-update-tenant";

export function EditTenantPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateTenant(id);
  const leave = () => router.push(`/tenants/${id}`);
  return (
    <>
      <SectionHeader section="tenants" title={t("tenants.edit")} />
      <QueryView query={useTenant(id)}>
        {(tenant) => (
          <TenantForm
            existing={tenant}
            onCancel={leave}
            onSave={async ({ servicingOrganizationId: _, ...values }) => {
              await update.mutateAsync({ ...values, version: tenant.version });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
