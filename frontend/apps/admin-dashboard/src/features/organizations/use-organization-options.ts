import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import type { UseQueryResult } from "@tanstack/react-query";
import { permissions } from "@/shared/permissions";
import type { OptionPage } from "@/shared/searchable-select";
import { useOrganizations } from "./use-organizations";

/** The companies and branches to choose from. With a permission, only those where the user has it. */
export function useOrganizationOptions(search: string, permission: string = permissions.organizations.view) {
  const { format } = useLocale();
  const isAllowed = usePermissionIn(permission);
  const query = useOrganizations({ page: 1, pageSize: 100, search });
  const allowed = query.data?.items.filter((x) => isAllowed(x.id)) ?? [];
  const data = query.data && {
    totalCount: query.data.totalCount - (query.data.items.length - allowed.length),
    options: allowed.map((x) => ({ value: x.id, label: format.text({ ar: x.nameAr, en: x.nameEn }) })),
  };
  return { ...query, data } as UseQueryResult<OptionPage>;
}
