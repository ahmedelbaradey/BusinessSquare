import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";
import type { ViewingScope } from "./viewing-scope";

export function useLeadViewings(scope: ViewingScope, leadId: string) {
  const api = useApi();
  const params = { path: { leadId } };
  return useQuery({
    queryKey: ["viewings", scope, "of-lead", leadId],
    queryFn: () => unwrap(scope === "all" ? api.GET("/api/v1/leads/{leadId}/viewings", { params }) : api.GET("/api/v1/my-leads/{leadId}/viewings", { params })),
  });
}
