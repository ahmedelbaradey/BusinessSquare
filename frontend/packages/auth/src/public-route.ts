import type { NextRequest } from "next/server";
import { apiBaseUrl } from "./config";
import { forwardedHeaders } from "./forwarded-headers";
import { refuse } from "./refusal";
import { relayedResponse } from "./relayed-response";
import { orUnavailable } from "./unavailable";

const maxBodyBytes = 64 * 1024;

/** Passes "/api/v1/public/..." on to the API for visitors, who have no session. */
export const publicRoute = orUnavailable(async (request: NextRequest) => {
  const { pathname, search } = request.nextUrl;
  if (!/^\/api\/v1\/public(\/[A-Za-z0-9-]+)+$/.test(pathname)) return refuse(404, "common.not_found");
  const isReading = request.method === "GET" || request.method === "HEAD";
  if (!isReading && Number(request.headers.get("content-length") ?? Infinity) > maxBodyBytes) return refuse(413, "common.request_too_large");
  const body = isReading ? undefined : await request.arrayBuffer();
  return relayedResponse(
    await fetch(`${apiBaseUrl()}${pathname}${search}`, { method: request.method, headers: forwardedHeaders(request), body, cache: "no-store", redirect: "manual" }),
  );
});
