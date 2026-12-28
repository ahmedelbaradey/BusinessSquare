"use client";

import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { OwnerForm } from "./owner-form";
import { useOwner } from "./use-owner";
import { useUpdateOwner } from "./use-update-owner";

export function EditOwnerPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateOwner(id);
  const leave = () => router.push("/owners");
  return (
    <>
      <SectionHeader section="owners" title={t("owners.edit")} />
      <QueryView query={useOwner(id)}>
        {(owner) => (
          <OwnerForm
            existing={owner}
            onCancel={leave}
            onSave={async (values) => {
              await update.mutateAsync({ details: values.details, version: owner.version });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
