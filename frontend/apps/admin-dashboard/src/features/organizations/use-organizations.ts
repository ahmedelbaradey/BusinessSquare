import { unwrap } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = {
  page: number;
  pageSize?: number;
  search?: string;
};

export function useOrganizations(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["organizations", filters],
    queryFn: () => unwrap(api.GET("/api/v1/organizations", { params: { query: { Page: filters.page, PageSize: filters.pageSize, Search: filters.search || undefined } } })),
    placeholderData: keepPreviousData,
  });
}
