import { Field, Select } from "@bs/ui";
import { useText } from "./use-text";

type Props = { label: string; value: string; options: { value: string; label: string }[]; onChange: (value: string) => void };

export function FilterSelect({ label, value, options, onChange }: Props) {
  const t = useText();
  return (
    <Field label={label}>
      <Select value={value} options={options} placeholder={t("common.all")} onChange={(e) => onChange(e.target.value)} />
    </Field>
  );
}
