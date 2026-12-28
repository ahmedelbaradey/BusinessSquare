import { useLocale } from "@bs/localization";
import type { UseQueryResult } from "@tanstack/react-query";
import type { OptionPage } from "@/shared/searchable-select";
import { useOwners } from "./use-owners";

export function useOwnerOptions(search: string) {
  const { format } = useLocale();
  const query = useOwners({ page: 1, pageSize: 100, search });
  const data = query.data && {
    totalCount: query.data.totalCount,
    options: query.data.items.map((x) => ({ value: x.id, label: format.text({ ar: x.nameAr, en: x.nameEn }) })),
  };
  return { ...query, data } as UseQueryResult<OptionPage>;
}
