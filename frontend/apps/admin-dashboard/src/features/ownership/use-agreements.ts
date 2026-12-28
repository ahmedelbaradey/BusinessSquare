import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useAgreements(propertyId: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["agreements", propertyId],
    queryFn: () => unwrap(api.GET("/api/v1/properties/{propertyId}/agreements", { params: { path: { propertyId } } })),
  });
}
