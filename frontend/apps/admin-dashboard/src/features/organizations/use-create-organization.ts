import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateOrganization() {
  const api = useApi();
  return useChange((body: Schemas["CreateOrganizationCommand"]) => unwrap(api.POST("/api/v1/organizations", { body })));
}
