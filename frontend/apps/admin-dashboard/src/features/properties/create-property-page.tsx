"use client";

import { PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { useText } from "@/shared/use-text";
import { PropertyForm } from "./property-form";
import { useCreateProperty } from "./use-create-property";

export function CreatePropertyPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateProperty();
  return (
    <>
      <PageHeader title={t("properties.create")} />
      <PropertyForm
        onCancel={() => router.push("/properties")}
        onSave={async (values) => {
          const id = await create.mutateAsync(values);
          router.push(`/properties/${id}`);
        }}
      />
    </>
  );
}
