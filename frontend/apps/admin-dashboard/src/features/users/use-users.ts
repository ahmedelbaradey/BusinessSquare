import { unwrap } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = {
  page: number;
  pageSize?: number;
  search?: string;
};

export function useUsers(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["users", filters],
    queryFn: () => unwrap(api.GET("/api/v1/users", { params: { query: { Page: filters.page, PageSize: filters.pageSize, Search: filters.search || undefined } } })),
    placeholderData: keepPreviousData,
  });
}
