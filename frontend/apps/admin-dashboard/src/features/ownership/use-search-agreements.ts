import { unwrap, type Schemas } from "@bs/api-client";
import { keepPreviousData, useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";

type Filters = { page: number; search?: string; type?: Schemas["AgreementType"]; status?: Schemas["AgreementStatus"] };

export function useSearchAgreements({ page, search, type, status }: Filters) {
  const api = useApi();
  return useQuery({
    queryKey: ["agreements", { page, search, type, status }],
    queryFn: () => unwrap(api.GET("/api/v1/agreements", { params: { query: { Page: page, Search: search || undefined, Type: type, Status: status } } })),
    placeholderData: keepPreviousData,
  });
}
