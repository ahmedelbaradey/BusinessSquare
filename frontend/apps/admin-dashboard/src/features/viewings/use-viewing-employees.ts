import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

/** The employees who may show the unit of a request. */
export function useViewingEmployees(leadId: string) {
  const api = useApi();
  return useQuery({
    queryKey: ["viewings", "employees", leadId],
    queryFn: () => unwrap(api.GET("/api/v1/leads/{leadId}/viewings/employees", { params: { path: { leadId } } })),
  });
}
