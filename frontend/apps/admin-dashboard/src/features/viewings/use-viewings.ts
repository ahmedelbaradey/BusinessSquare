import { unwrap } from "@bs/api-client";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";
import type { ViewingScope } from "./viewing-scope";

export function useViewings(scope: ViewingScope, from: string, to: string) {
  const api = useApi();
  const params = { query: { From: from, To: to } };
  return useQuery({
    queryKey: ["viewings", scope, from, to],
    queryFn: () => unwrap(scope === "all" ? api.GET("/api/v1/viewings", { params }) : api.GET("/api/v1/my-viewings", { params })),
    placeholderData: keepPreviousData,
  });
}
