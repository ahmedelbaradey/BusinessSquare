import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useMembers(tenantId: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["tenant", tenantId, "members"],
    queryFn: () => unwrap(api.GET("/api/v1/tenants/{id}/members", { params: { path: { id: tenantId } } })),
  });
}
