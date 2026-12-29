import { useLocale } from "@bs/localization";
import type { UseQueryResult } from "@tanstack/react-query";
import type { OptionPage } from "@/shared/searchable-select";
import { usePropertyNames } from "./use-property-names";

export function usePropertyNameOptions(search: string) {
  const { format } = useLocale();
  const query = usePropertyNames({ search });
  const data = query.data && {
    totalCount: query.data.totalCount,
    options: query.data.items.map((x) => ({ value: x.id, label: format.text({ ar: x.nameAr, en: x.nameEn }) })),
  };
  return { ...query, data } as UseQueryResult<OptionPage>;
}
