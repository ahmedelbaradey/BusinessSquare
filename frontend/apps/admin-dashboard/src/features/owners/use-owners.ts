import { unwrap } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = {
  page: number;
  pageSize?: number;
  search?: string;
};

export function useOwners(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["owners", filters],
    queryFn: () => unwrap(api.GET("/api/v1/owners", { params: { query: { Page: filters.page, PageSize: filters.pageSize, Search: filters.search || undefined } } })),
    placeholderData: keepPreviousData,
  });
}
