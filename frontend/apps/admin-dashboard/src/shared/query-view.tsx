import { ErrorState, LoadingState } from "@bs/ui";
import type { UseQueryResult } from "@tanstack/react-query";
import type { ReactNode } from "react";
import { useErrorText } from "./use-error-text";
import { useText } from "./use-text";

/** Shows loading and failure the same way everywhere, and the content once there is some. */
export function QueryView<T>({ query, children }: { query: UseQueryResult<T>; children: (data: T) => ReactNode }) {
  const t = useText();
  const errorText = useErrorText();
  if (query.data !== undefined) return children(query.data);
  if (query.isError) return <ErrorState message={errorText(query.error)} retryLabel={t("common.retry")} onRetry={() => query.refetch()} />;
  return <LoadingState label={t("common.loading")} />;
}
