import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useLeadEmployees(id: string) {
  const api = useApi();
  return useQuery({ queryKey: ["leads", id, "employees"], queryFn: () => unwrap(api.GET("/api/v1/leads/{id}/employees", { params: { path: { id } } })) });
}
