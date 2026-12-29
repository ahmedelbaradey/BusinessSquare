import { Field, Input, Select, type IconName } from "@bs/ui";
import type { UseQueryResult } from "@tanstack/react-query";
import { useState } from "react";
import { useText } from "./use-text";

type Option = { value: string; label: string };
export type OptionPage = { options: Option[]; totalCount: number };
type Props = {
  label: string;
  icon?: IconName;
  value: string;
  onChange: (value: string, label: string) => void;
  /** Loads the choices for a search text. */
  useOptions: (search: string) => UseQueryResult<OptionPage>;
  error?: string;
  required?: boolean;
  /** Text of the empty choice. */
  placeholder?: string;
};

/** A select for lists that can outgrow one page: when they do, a search field appears above it. */
export function SearchableSelect({ label, icon, value, onChange, useOptions, error, required, placeholder }: Props) {
  const t = useText();
  const [search, setSearch] = useState("");
  const { data, isPending } = useOptions(search);
  const [chosen, setChosen] = useState<Option>();
  const options = data?.options ?? [];
  const shown = chosen && chosen.value === value && !options.some((x) => x.value === value) ? [chosen, ...options] : options;
  const needsSearch = search !== "" || (data !== undefined && data.totalCount > data.options.length);
  return (
    <div className="stack">
      {needsSearch && (
        <Field label={t("common.searchIn", { list: label })} icon="search">
          <Input type="search" maxLength={100} value={search} onChange={(e) => setSearch(e.target.value)} />
        </Field>
      )}
      <Field label={label} icon={icon} error={error} required={required}>
        <Select
          value={value}
          options={shown}
          placeholder={isPending ? t("common.loading") : (placeholder ?? t("common.choose"))}
          onChange={(e) => {
            const option = shown.find((x) => x.value === e.target.value);
            setChosen(option);
            onChange(e.target.value, option?.label ?? "");
          }}
        />
      </Field>
    </div>
  );
}
