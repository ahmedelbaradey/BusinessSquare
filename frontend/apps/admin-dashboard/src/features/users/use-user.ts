import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useUser(id: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["user", id],
    queryFn: () => unwrap(api.GET("/api/v1/users/{id}", { params: { path: { id } } })),
  });
}
