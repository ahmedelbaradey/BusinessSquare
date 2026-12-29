import { unwrap } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = { page: number; search: string };

export function useMyLeads(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["my-leads", filters],
    queryFn: () => unwrap(api.GET("/api/v1/my-leads", { params: { query: { Page: filters.page, Search: filters.search || undefined } } })),
    placeholderData: keepPreviousData,
  });
}
