import type { Schemas } from "@bs/api-client";
import { Card, CheckboxGroup, Field, Input, Select, Textarea } from "@bs/ui";
import { useState } from "react";
import { usePropertyOptions } from "@/features/properties/use-property-options";
import { FormActions } from "@/shared/form-actions";
import { permissions } from "@/shared/permissions";
import { SearchableSelect } from "@/shared/searchable-select";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { FloorSelect } from "./floor-select";
import { deliveryLevels, unitTypes } from "./unit-values";

const useOptions = (search: string) => usePropertyOptions(search, permissions.units.create);

export type UnitValues = Schemas["CreateUnitCommand"];
type Place = { propertyId: string; floorId: string };
type Props = { existing?: Schemas["UnitDto"]; place?: Place; onSave: (values: UnitValues) => Promise<unknown>; onCancel: () => void };

/** A unit may move to another floor of its property, but never to another property. */
export function UnitForm({ existing, place, onSave, onCancel }: Props) {
  const t = useText();
  const rules = useRules();
  const [propertyId, setPropertyId] = useState(existing?.propertyId ?? place?.propertyId ?? "");
  const form = useApiForm<UnitValues>(
    {
      floorId: existing?.floorId ?? place?.floorId ?? "",
      code: existing?.code ?? "",
      details: {
        type: existing?.type ?? "PrivateOffice",
        areaSqm: existing?.areaSqm,
        capacity: existing?.capacity ?? null,
        nameAr: existing?.nameAr ?? null,
        nameEn: existing?.nameEn ?? null,
        descriptionAr: existing?.descriptionAr ?? null,
        descriptionEn: existing?.descriptionEn ?? null,
        deliveryLevels: existing?.deliveryLevels ?? [],
      },
    },
    onSave,
  );
  return (
    <Card>
      <form className="stack" onSubmit={form.submit} noValidate>
        <div className="form-grid">
          {!existing && (
            <SearchableSelect
              label={t("units.property")}
              value={propertyId}
              onChange={(value) => {
                setPropertyId(value);
                form.setValue("floorId", "");
              }}
              useOptions={useOptions}
              required
            />
          )}
          {propertyId && (
            <FloorSelect propertyId={propertyId} value={form.watch("floorId")} onChange={(value) => form.setValue("floorId", value)} error={form.errorOf("floorId")} />
          )}
          {!existing && (
            <Field label={t("form.code.label")} error={form.errorOf("code")} required>
              <Input dir="ltr" {...form.register("code", rules.code)} />
            </Field>
          )}
          <Field label={t("form.type")} error={form.errorOf("details.type")} required>
            <Select options={unitTypes.map((x) => ({ value: x, label: t(`unitType.${x}`) }))} {...form.register("details.type", rules.choice)} />
          </Field>
        <Field label={t("units.area")} error={form.errorOf("details.areaSqm")} required>
          <Input type="number" step="0.01" dir="ltr" {...form.register("details.areaSqm", rules.number(0.01, 999999))} />
        </Field>
        <Field label={t("units.capacity")} error={form.errorOf("details.capacity")}>
          <Input type="number" step="1" dir="ltr" {...form.register("details.capacity", rules.optionalNumber(1, 10000))} />
        </Field>
        <Field label={t("units.publicNameAr")} error={form.errorOf("details.nameAr")}>
          <Input dir="rtl" lang="ar" {...form.register("details.nameAr", rules.optionalText(200))} />
        </Field>
        <Field label={t("units.publicNameEn")} error={form.errorOf("details.nameEn")}>
          <Input dir="ltr" lang="en" {...form.register("details.nameEn", rules.optionalText(200))} />
        </Field>
        <Field label={t("form.descriptionAr")} error={form.errorOf("details.descriptionAr")} wide>
          <Textarea dir="rtl" lang="ar" {...form.register("details.descriptionAr", rules.optionalText(4000))} />
        </Field>
        <Field label={t("form.descriptionEn")} error={form.errorOf("details.descriptionEn")} wide>
          <Textarea dir="ltr" lang="en" {...form.register("details.descriptionEn", rules.optionalText(4000))} />
        </Field>
        </div>
        <CheckboxGroup
          label={t("units.deliveryLevels")}
          hint={t("units.deliveryLevelsHint")}
          options={deliveryLevels.map((x) => ({ value: x, label: t(`deliveryLevel.${x}`) }))}
          value={form.watch("details.deliveryLevels") ?? []}
          onChange={(value) => form.setValue("details.deliveryLevels", value as Schemas["DeliveryLevel"][])}
          error={form.errorOf("details.deliveryLevels")}
        />
        <FormActions error={form.formError} busy={form.busy} onCancel={onCancel} />
      </form>
    </Card>
  );
}
