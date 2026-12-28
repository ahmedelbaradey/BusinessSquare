import { unwrap, type Schemas } from "@bs/api-client";
import { useQuery, keepPreviousData } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = {
  page: number;
  pageSize?: number;
  search?: string;
  operatingModel?: Schemas["OperatingModel"];
};

export function useProperties(filters: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["properties", filters],
    queryFn: () => unwrap(api.GET("/api/v1/properties", { params: { query: { Page: filters.page, PageSize: filters.pageSize, Search: filters.search || undefined, OperatingModel: filters.operatingModel } } })),
    placeholderData: keepPreviousData,
  });
}
