"use client";

import { useRouter, useSearchParams } from "next/navigation";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { UnitForm } from "./unit-form";
import { useCreateUnit } from "./use-create-unit";

export function CreateUnitPage() {
  const t = useText();
  const router = useRouter();
  const params = useSearchParams();
  const place = { propertyId: params.get("property") ?? "", floorId: params.get("floor") ?? "" };
  const create = useCreateUnit();
  return (
    <>
      <SectionHeader section="units" title={t("units.create")} />
      <UnitForm
        place={place}
        onCancel={() => router.push("/units")}
        onSave={async (values) => {
          const id = await create.mutateAsync(values);
          router.push(`/units/${id}`);
        }}
      />
    </>
  );
}
