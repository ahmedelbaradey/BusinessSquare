import { unwrap } from "@bs/api-client";
import { useQuery } from "@tanstack/react-query";
import { useApi } from "@/shared/use-api";
import { whileWaiting } from "./while-waiting";

export function useLead(id: string) {
  const api = useApi();
  return useQuery({ queryKey: ["leads", id], queryFn: () => unwrap(api.GET("/api/v1/leads/{id}", { params: { path: { id } } })), refetchInterval: whileWaiting });
}
