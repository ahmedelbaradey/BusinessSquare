import type { Schemas } from "@bs/api-client";
import { Field, Input, Select } from "@bs/ui";
import { FormActions } from "@/shared/form-actions";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { SearchableSelect } from "@/shared/searchable-select";
import { useOwnerOptions } from "@/features/owners/use-owner-options";
import { agreementTypes } from "./agreement-values";
import { PlaceFields } from "./place-fields";
import { useDraftAgreement } from "./use-draft-agreement";

type Props = { propertyId: string; close: () => void };

export function DraftAgreementForm({ propertyId, close }: Props) {
  const t = useText();
  const rules = useRules();
  const draft = useDraftAgreement(propertyId);
  const empty = { ownerId: "", type: "Management", coverage: "Property", placeId: null, referenceNumber: "", startDate: "", endDate: null } as const;
  const form = useApiForm<Schemas["DraftAgreementRequest"]>(empty, async (values) => {
    await draft.mutateAsync(values);
    close();
  });
  return (
    <form className="stack" onSubmit={form.submit} noValidate>
      <div className="form-grid">
        <SearchableSelect
          label={t("ownership.owner")}
          value={form.watch("ownerId")}
          onChange={(value) => form.setValue("ownerId", value)}
          useOptions={useOwnerOptions}
          error={form.errorOf("ownerId")}
          required
        />
        <Field label={t("form.type")} error={form.errorOf("type")} required>
          <Select options={agreementTypes.map((x) => ({ value: x, label: t(`agreementType.${x}`) }))} {...form.register("type", rules.choice)} />
        </Field>
        <PlaceFields
          propertyId={propertyId}
          value={{ coverage: form.watch("coverage"), placeId: form.watch("placeId") }}
          onChange={(x) => {
            form.setValue("coverage", x.coverage);
            form.setValue("placeId", x.placeId);
          }}
          error={form.errorOf("placeId")}
        />
        <Field label={t("agreements.reference")} error={form.errorOf("referenceNumber")} required>
          <Input dir="ltr" {...form.register("referenceNumber", rules.text(50))} />
        </Field>
        <Field label={t("agreements.start")} error={form.errorOf("startDate")} required>
          <Input type="date" {...form.register("startDate", rules.date)} />
        </Field>
        <Field label={t("agreements.endOptional")} error={form.errorOf("endDate")}>
          <Input type="date" {...form.register("endDate", rules.optionalDate)} />
        </Field>
      </div>
      <FormActions error={form.formError} busy={form.busy} onCancel={close} />
    </form>
  );
}
