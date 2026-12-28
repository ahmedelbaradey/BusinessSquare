import createClient from "openapi-fetch";
import type { paths } from "./schema";

/** Calls go to the portal's own origin; its server adds the access token (see @bs/auth). */
export const createApiClient = (language: string) =>
  createClient<paths>({ baseUrl: "", headers: { "Accept-Language": language } });

export type ApiClient = ReturnType<typeof createApiClient>;
