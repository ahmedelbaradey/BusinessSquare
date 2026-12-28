import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useTenant(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["tenant", id],
    queryFn: () => unwrap(api.GET("/api/v1/tenants/{id}", { params: { path: { id } } })),
  });
}
