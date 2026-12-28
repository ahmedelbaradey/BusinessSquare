import type { NextRequest } from "next/server";
import { apiBaseUrl } from "./config";
import { forwardedHeaders } from "./forwarded-headers";
import { refreshOnce } from "./refresh";
import { readTokens } from "./token-cookies";
import type { AuthTokens } from "./tokens";

/** `renewed`: new tokens to store; null when the session is over; undefined when nothing changed. */
export type ApiCall = { response: Response; renewed?: AuthTokens | null };

/** Calls the API as the signed-in user, renewing the access token when it has run out. */
export async function callApi(request: NextRequest, pathAndQuery: string): Promise<ApiCall> {
  const { access, refresh } = readTokens(request);
  const headers = forwardedHeaders(request);
  const body = request.method === "GET" || request.method === "HEAD" ? undefined : await request.arrayBuffer();
  const send = (token?: string) => {
    const sent = new Headers(headers);
    if (token) sent.set("authorization", `Bearer ${token}`);
    return fetch(`${apiBaseUrl()}${pathAndQuery}`, { method: request.method, headers: sent, body, cache: "no-store", redirect: "manual" });
  };

  if (access) {
    const response = await send(access);
    if (response.status !== 401 || !refresh) return { response };
    await response.arrayBuffer(); // Read to the end: Next.js duplicates the stream, so cancelling this copy would never finish.
  }
  if (!refresh) return { response: await send() };

  const renewed = await refreshOnce(refresh, headers);
  return { response: await send(renewed?.accessToken), renewed };
}
