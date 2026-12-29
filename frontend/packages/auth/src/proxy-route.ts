import type { NextRequest } from "next/server";
import { callApi } from "./call-api";
import { refuse } from "./refusal";
import { relayedResponse } from "./relayed-response";
import { crossOriginRefusal, isSameOrigin } from "./same-origin";
import { clearTokens, writeTokens } from "./token-cookies";
import { orUnavailable } from "./unavailable";

/** Their responses carry tokens, which must never reach page scripts. */
const withheld = ["/api/v1/auth/sign-in", "/api/v1/auth/refresh"];
const maxBodyBytes = 11 * 1024 * 1024;

/** Passes "/api/v1/..." on to the API with the user's token attached. */
export const proxyRoute = orUnavailable(async (request: NextRequest) => {
  if (request.method !== "GET" && !isSameOrigin(request)) return crossOriginRefusal();
  const { pathname, search } = request.nextUrl;
  if (!/^\/api\/v1(\/[A-Za-z0-9-]+)+$/.test(pathname) || withheld.includes(pathname.toLowerCase())) return refuse(404, "common.not_found");
  if (Number(request.headers.get("content-length") ?? 0) > maxBodyBytes) return refuse(413, "common.request_too_large");

  const { response, renewed } = await callApi(request, pathname + search);
  const result = relayedResponse(response);
  if (renewed) writeTokens(result, renewed);
  if (renewed === null) clearTokens(result);
  return result;
});
