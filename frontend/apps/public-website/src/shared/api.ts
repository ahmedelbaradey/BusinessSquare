import "server-only";
import { createApiClient } from "@bs/api-client";
import { apiBaseUrl } from "@bs/auth/server";
import type { Locale } from "@bs/localization";

/** The API as this server reaches it. Nothing is cached: a unit leaves the website the moment it is taken (R01). */
export const apiFor = (locale: Locale) => createApiClient(locale, apiBaseUrl());
