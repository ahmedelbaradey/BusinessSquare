"use client";

import { PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { useText } from "@/shared/use-text";
import { TenantForm } from "./tenant-form";
import { useCreateTenant } from "./use-create-tenant";

export function CreateTenantPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateTenant();
  return (
    <>
      <PageHeader title={t("tenants.create")} />
      <TenantForm
        onCancel={() => router.push("/tenants")}
        onSave={async ({ status: _, ...values }) => router.push(`/tenants/${await create.mutateAsync(values)}`)}
      />
    </>
  );
}
