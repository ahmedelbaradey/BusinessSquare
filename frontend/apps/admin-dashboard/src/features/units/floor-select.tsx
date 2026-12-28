import { useLocale } from "@bs/localization";
import { Field, Select } from "@bs/ui";
import { useProperty } from "@/features/properties/use-property";
import { useText } from "@/shared/use-text";

type Props = { propertyId: string; value: string; onChange: (floorId: string) => void; error?: string };

export function FloorSelect({ propertyId, value, onChange, error }: Props) {
  const t = useText();
  const { format } = useLocale();
  const { data } = useProperty(propertyId);
  const options = (data?.buildings ?? []).flatMap((building) =>
    building.floors.map((floor) => ({
      value: floor.id,
      label: t("units.floorOption", { building: format.text({ ar: building.nameAr, en: building.nameEn }), number: floor.number }),
    })),
  );
  const hint = data && options.length === 0 ? t("units.propertyHasNoFloors") : undefined;
  return (
    <Field label={t("units.floor")} error={error} hint={hint} required>
      <Select value={value} options={options} placeholder={data ? t("common.choose") : t("common.loading")} onChange={(e) => onChange(e.target.value)} />
    </Field>
  );
}
