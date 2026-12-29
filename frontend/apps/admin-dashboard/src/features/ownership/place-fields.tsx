import type { Schemas } from "@bs/api-client";
import { Field, Select } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { agreementCoverages } from "./agreement-values";
import { useAgreementPlaces } from "./use-agreement-places";
import { usePlaceText } from "./use-place-text";

type Covered = { coverage: Schemas["AgreementCoverage"]; placeId: string | null };
type Props = { propertyId: string; value: Covered; onChange: (value: Covered) => void; error?: string };

/** What an agreement covers: the whole property, or one building, floor or unit in it. */
export function PlaceFields({ propertyId, value, onChange, error }: Props) {
  const t = useText();
  const placeText = usePlaceText();
  const { data, isPending } = useAgreementPlaces(propertyId);
  const places = data?.filter((x) => x.coverage === value.coverage) ?? [];
  return (
    <>
      <Field label={t("agreements.covers")} required>
        <Select
          value={value.coverage}
          options={agreementCoverages.map((x) => ({ value: x, label: t(`agreementCoverage.${x}`) }))}
          onChange={(e) => onChange({ coverage: e.target.value as Covered["coverage"], placeId: null })}
        />
      </Field>
      {value.coverage !== "Property" && (
        <Field label={t("agreements.which")} error={error} required>
          <Select
            value={value.placeId ?? ""}
            options={places.map((x) => ({ value: x.id, label: placeText(x) }))}
            placeholder={isPending ? t("common.loading") : t("common.choose")}
            onChange={(e) => onChange({ ...value, placeId: e.target.value || null })}
          />
        </Field>
      )}
    </>
  );
}
