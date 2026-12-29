import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";
import type { ViewingScope } from "./viewing-scope";

export function useRescheduleViewing(scope: ViewingScope, id: string) {
  const api = useApi();
  const params = { path: { id } };
  return useChange(({ startsAt, employeeId, version }: Schemas["RescheduleViewingRequest"]) =>
    unwrap(
      scope === "all"
        ? api.PUT("/api/v1/viewings/{id}/appointment", { params, body: { startsAt, employeeId, version } })
        : api.PUT("/api/v1/my-viewings/{id}/appointment", { params, body: { startsAt, version } }),
    ),
  );
}
