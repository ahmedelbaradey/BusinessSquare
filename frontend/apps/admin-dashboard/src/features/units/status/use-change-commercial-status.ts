import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChangeCommercialStatus(id: string) {
  const api = useApi();
  return useChange((body: Schemas["ChangeCommercialStatusRequest"]) => unwrap(api.PUT("/api/v1/units/{id}/commercial-status", { params: { path: { id } }, body })));
}
