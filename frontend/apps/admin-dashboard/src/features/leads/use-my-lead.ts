import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useMyLead(id: string) {
  const api = useApi();
  return useQuery({ queryKey: ["my-leads", id], queryFn: () => unwrap(api.GET("/api/v1/my-leads/{id}", { params: { path: { id } } })) });
}
