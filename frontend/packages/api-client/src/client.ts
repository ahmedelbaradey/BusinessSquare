import createClient from "openapi-fetch";
import type { paths } from "./schema";

/** From a page, calls go to its own origin, whose server passes them on (see @bs/auth). A server names the API itself. */
export const createApiClient = (language: string, baseUrl = "") =>
  createClient<paths>({ baseUrl, headers: { "Accept-Language": language } });

export type ApiClient = ReturnType<typeof createApiClient>;
