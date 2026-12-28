import { ApiError } from "@bs/api-client";
import { useCallback } from "react";
import { useText } from "./use-text";

/** The API's own localized message, or a general one when there was no answer at all. */
export function useErrorText() {
  const t = useText();
  return useCallback((error: unknown) => (error instanceof ApiError && error.message ? error.message : t("common.unexpectedError")), [t]);
}
