"use client";

import { PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { useText } from "@/shared/use-text";
import { OrganizationForm } from "./organization-form";
import { useCreateOrganization } from "./use-create-organization";

export function CreateOrganizationPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateOrganization();
  return (
    <>
      <PageHeader title={t("organizations.create")} />
      <OrganizationForm
        onCancel={() => router.push("/organizations")}
        onSave={async (values) => {
          await create.mutateAsync(values);
          router.push("/organizations");
        }}
      />
    </>
  );
}
