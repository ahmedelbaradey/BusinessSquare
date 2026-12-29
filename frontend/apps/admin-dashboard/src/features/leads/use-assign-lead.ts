import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useAssignLead(id: string) {
  const api = useApi();
  return useChange((body: Schemas["AssignLeadRequest"]) => unwrap(api.PUT("/api/v1/leads/{id}/employee", { params: { path: { id } }, body })));
}
