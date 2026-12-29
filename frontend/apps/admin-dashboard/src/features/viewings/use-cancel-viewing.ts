import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";
import type { ViewingScope } from "./viewing-scope";

export function useCancelViewing(scope: ViewingScope, id: string) {
  const api = useApi();
  const params = { path: { id } };
  return useChange((body: Schemas["CancelViewingRequest"]) =>
    unwrap(scope === "all" ? api.PUT("/api/v1/viewings/{id}/cancellation", { params, body }) : api.PUT("/api/v1/my-viewings/{id}/cancellation", { params, body })),
  );
}
