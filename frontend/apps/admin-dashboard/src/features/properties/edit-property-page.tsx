"use client";

import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { PropertyForm } from "./property-form";
import { useProperty } from "./use-property";
import { useUpdateProperty } from "./use-update-property";

export function EditPropertyPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateProperty(id);
  const leave = () => router.push(`/properties/${id}`);
  return (
    <>
      <SectionHeader section="properties" title={t("properties.edit")} />
      <QueryView query={useProperty(id)}>
        {(property) => (
          <PropertyForm
            existing={property}
            onCancel={leave}
            onSave={async (values) => {
              await update.mutateAsync({ details: values.details, isActive: values.isActive, version: property.version });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
