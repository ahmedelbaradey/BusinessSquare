"use client";

import { useRouter } from "next/navigation";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { OwnerForm } from "./owner-form";
import { useCreateOwner } from "./use-create-owner";

export function CreateOwnerPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateOwner();
  return (
    <>
      <SectionHeader section="owners" title={t("owners.create")} />
      <OwnerForm
        onCancel={() => router.push("/owners")}
        onSave={async (values) => {
          await create.mutateAsync(values);
          router.push("/owners");
        }}
      />
    </>
  );
}
