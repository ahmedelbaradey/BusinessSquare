import { ApiError } from "@bs/api-client";
import { useCallback } from "react";
import { useText } from "./use-text";

/** Errors from the portal's own server, which come without a message. */
const portalErrors = {
  "common.service_unavailable": "common.serviceUnavailable",
  "common.request_too_large": "common.requestTooLarge",
} as const;

const isPortalError = (code: string | null): code is keyof typeof portalErrors => code !== null && code in portalErrors;

/** The API's own localized message, the portal's for its own errors, or a general one when there was no answer at all. */
export function useErrorText() {
  const t = useText();
  return useCallback(
    (error: unknown) => {
      if (!(error instanceof ApiError)) return t("common.unexpectedError");
      if (error.message) return error.message;
      return t(isPortalError(error.code) ? portalErrors[error.code] : "common.unexpectedError");
    },
    [t],
  );
}
