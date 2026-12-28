"use client";

import { PageHeader } from "@bs/ui";
import { useRouter } from "next/navigation";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { UnitForm } from "./unit-form";
import { useUnit } from "./use-unit";
import { useUpdateUnit } from "./use-update-unit";

export function EditUnitPage({ id }: { id: string }) {
  const t = useText();
  const router = useRouter();
  const update = useUpdateUnit(id);
  const leave = () => router.push(`/units/${id}`);
  return (
    <>
      <PageHeader title={t("units.edit")} />
      <QueryView query={useUnit(id)}>
        {(unit) => (
          <UnitForm
            existing={unit}
            onCancel={leave}
            onSave={async (values) => {
              await update.mutateAsync({ floorId: values.floorId, details: values.details, version: unit.version });
              leave();
            }}
          />
        )}
      </QueryView>
    </>
  );
}
