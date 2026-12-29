import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useAgreementPlaces(propertyId: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["agreement-places", propertyId],
    queryFn: () => unwrap(api.GET("/api/v1/properties/{propertyId}/agreements/places", { params: { path: { propertyId } } })),
  });
}
