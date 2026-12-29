"use client";

import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { OrganizationForm } from "./organization-form";
import { useOrganization } from "./use-organization";
import { useUpdateOrganization } from "./use-update-organization";

export function EditOrganizationPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateOrganization(id);
  const leave = () => router.push("/organizations");
  return (
    <>
      <SectionHeader section="organizations" title={t("organizations.edit")} />
      <QueryView query={useOrganization(id)}>
        {(organization) => (
          <OrganizationForm
            existing={organization}
            onCancel={leave}
            onSave={async (values) => {
              await update.mutateAsync({ ...values, version: organization.version });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
