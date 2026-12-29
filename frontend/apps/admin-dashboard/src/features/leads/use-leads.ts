import { unwrap, type Schemas } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = { page: number; search: string; assigned?: boolean; delivery?: Schemas["DeliveryStatus"] };

export function useLeads(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["leads", filters],
    queryFn: () => unwrap(api.GET("/api/v1/leads", { params: { query: { Page: filters.page, Search: filters.search || undefined, Assigned: filters.assigned, Delivery: filters.delivery } } })),
    placeholderData: keepPreviousData,
  });
}
