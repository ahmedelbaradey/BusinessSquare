import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";
import type { ViewingScope } from "./viewing-scope";

/** Somebody who plans their own viewing shows the unit themselves, so the API is not told by whom. */
export function usePlanViewing(scope: ViewingScope, leadId: string) {
  const api = useApi();
  const params = { path: { leadId } };
  return useChange(({ startsAt, employeeId }: Schemas["PlanViewingRequest"]) =>
    unwrap(
      scope === "all"
        ? api.POST("/api/v1/leads/{leadId}/viewings", { params, body: { startsAt, employeeId } })
        : api.POST("/api/v1/my-leads/{leadId}/viewings", { params, body: { startsAt } }),
    ),
  );
}
