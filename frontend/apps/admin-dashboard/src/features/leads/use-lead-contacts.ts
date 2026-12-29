import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

export function useLeadContacts(id: string) {
  const api = useApi();
  return useQuery({ queryKey: ["leads", id, "contacts"], queryFn: () => unwrap(api.GET("/api/v1/leads/{id}/contacts", { params: { path: { id } } })) });
}
