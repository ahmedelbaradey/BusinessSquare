import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useOwner(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["owner", id],
    queryFn: () => unwrap(api.GET("/api/v1/owners/{id}", { params: { path: { id } } })),
  });
}
