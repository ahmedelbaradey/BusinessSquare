import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useOwnerships(propertyId: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["ownerships", propertyId],
    queryFn: () => unwrap(api.GET("/api/v1/properties/{propertyId}/ownerships", { params: { path: { propertyId } } })),
  });
}
