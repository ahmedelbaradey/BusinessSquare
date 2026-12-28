import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useUpdateUser(id: string) {
  const api = useApi();
  return useChange((body: Schemas["UpdateUserRequest"]) => unwrap(api.PUT("/api/v1/users/{id}", { params: { path: { id } }, body })));
}
