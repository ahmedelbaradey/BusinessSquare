import { Field, Select, type IconName } from "@bs/ui";
import { useText } from "./use-text";

type Props = { label: string; icon?: IconName; value: string; options: { value: string; label: string }[]; onChange: (value: string) => void };

export function FilterSelect({ label, icon, value, options, onChange }: Props) {
  const t = useText();
  return (
    <Field label={label} icon={icon}>
      <Select value={value} options={options} placeholder={t("common.all")} onChange={(e) => onChange(e.target.value)} />
    </Field>
  );
}
