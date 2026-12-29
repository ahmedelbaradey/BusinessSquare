import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useChooseLeadContact(id: string) {
  const api = useApi();
  return useChange((body: Schemas["ChooseLeadContactRequest"]) => unwrap(api.PUT("/api/v1/leads/{id}/contact", { params: { path: { id } }, body })));
}
