import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";
import type { ViewingScope } from "./viewing-scope";

export function useViewing(scope: ViewingScope, id: string) {
  const api = useApi();
  const params = { path: { id } };
  return useQuery({
    queryKey: ["viewings", scope, id],
    queryFn: () => unwrap(scope === "all" ? api.GET("/api/v1/viewings/{id}", { params }) : api.GET("/api/v1/my-viewings/{id}", { params })),
  });
}
