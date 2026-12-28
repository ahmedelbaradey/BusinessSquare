import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { CheckboxGroup, Field, Input } from "@bs/ui";
import { useState } from "react";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { useOrganizationOptions } from "./use-organization-options";

type Props = {
  value: string[];
  onChange: (value: string[]) => void;
  /** Already assigned, so listed even when they are not on the first page. */
  assigned?: Schemas["UserOrganizationDto"][];
  error?: string;
};

export function OrganizationPicker({ value, onChange, assigned = [], error }: Props) {
  const t = useText();
  const { format } = useLocale();
  const [search, setSearch] = useState("");
  const query = useOrganizationOptions(search);
  const known = search ? [] : assigned.map((x) => ({ value: x.id, label: format.text(x.name) }));
  return (
    <QueryView query={query}>
      {({ options, totalCount }) => (
        <div className="stack">
          {(search !== "" || totalCount > options.length) && (
            <Field label={t("common.searchIn", { list: t("nav.organizations") })}>
              <Input type="search" maxLength={100} value={search} onChange={(e) => setSearch(e.target.value)} />
            </Field>
          )}
          <CheckboxGroup
            label={t("users.organizations")}
            hint={t("users.organizationsHint")}
            options={[...known.filter((x) => !options.some((o) => o.value === x.value)), ...options]}
            value={value}
            onChange={onChange}
            error={error}
          />
        </div>
      )}
    </QueryView>
  );
}
