import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useUnit(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["unit", id],
    queryFn: () => unwrap(api.GET("/api/v1/units/{id}", { params: { path: { id } } })),
  });
}
