import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useProperty(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["property", id],
    queryFn: () => unwrap(api.GET("/api/v1/properties/{id}", { params: { path: { id } } })),
  });
}
