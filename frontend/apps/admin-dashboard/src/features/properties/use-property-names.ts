import { unwrap } from "@bs/api-client";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = { search?: string; propertyId?: string };

/** The names of properties, for people who see their agreements but may not open them. */
export function usePropertyNames({ search, propertyId }: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["property-names", { search, propertyId }],
    queryFn: () => unwrap(api.GET("/api/v1/properties/names", { params: { query: { PageSize: 100, Search: search || undefined, PropertyId: propertyId } } })),
    placeholderData: propertyId ? undefined : keepPreviousData,
  });
}
