import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChangeAvailability(id: string) {
  const api = useApi();
  return useChange((body: Schemas["ChangeAvailabilityRequest"]) => unwrap(api.PUT("/api/v1/units/{id}/availability", { params: { path: { id } }, body })));
}
