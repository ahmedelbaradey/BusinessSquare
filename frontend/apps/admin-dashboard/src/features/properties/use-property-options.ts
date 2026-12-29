import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import type { UseQueryResult } from "@tanstack/react-query";
import { permissions } from "@/shared/permissions";
import type { OptionPage } from "@/shared/searchable-select";
import { useProperties } from "./use-properties";

/** The properties to choose from. With a permission, only those run by a company or branch where the user has it. */
export function usePropertyOptions(search: string, permission: string = permissions.properties.view) {
  const { format } = useLocale();
  const isAllowed = usePermissionIn(permission);
  const query = useProperties({ page: 1, pageSize: 100, search });
  const allowed = query.data?.items.filter((x) => isAllowed(x.operatorOrganizationId)) ?? [];
  const data = query.data && {
    totalCount: query.data.totalCount - (query.data.items.length - allowed.length),
    options: allowed.map((x) => ({ value: x.id, label: format.text({ ar: x.nameAr, en: x.nameEn }) })),
  };
  return { ...query, data } as UseQueryResult<OptionPage>;
}
