import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useOrganization(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["organization", id],
    queryFn: () => unwrap(api.GET("/api/v1/organizations/{id}", { params: { path: { id } } })),
  });
}
