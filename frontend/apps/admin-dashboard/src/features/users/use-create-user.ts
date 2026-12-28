import { unwrap, type Schemas } from "@bs/api-client";
import { useApi } from "@/shared/use-api";
import { useChange } from "@/shared/use-change";

export function useCreateUser() {
  const api = useApi();
  return useChange((body: Schemas["CreateUserCommand"]) => unwrap(api.POST("/api/v1/users", { body })));
}
