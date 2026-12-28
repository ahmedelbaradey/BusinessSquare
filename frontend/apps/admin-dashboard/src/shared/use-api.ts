import { createApiClient } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useMemo } from "react";

export function useApi() {
  const { locale } = useLocale();
  return useMemo(() => createApiClient(locale), [locale]);
}
