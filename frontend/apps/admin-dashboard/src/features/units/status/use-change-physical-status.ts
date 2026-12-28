import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChangePhysicalStatus(id: string) {
  const api = useApi();
  return useChange((body: Schemas["ChangePhysicalStatusRequest"]) => unwrap(api.PUT("/api/v1/units/{id}/physical-status", { params: { path: { id } }, body })));
}
