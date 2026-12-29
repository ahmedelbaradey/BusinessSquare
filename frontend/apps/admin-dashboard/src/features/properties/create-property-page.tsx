"use client";

import { useRouter } from "next/navigation";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { PropertyForm } from "./property-form";
import { useCreateProperty } from "./use-create-property";

export function CreatePropertyPage() {
  const t = useText();
  const router = useRouter();
  const create = useCreateProperty();
  return (
    <>
      <SectionHeader section="properties" title={t("properties.create")} />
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
