import { NextResponse, type NextRequest } from "next/server";
import { callApi } from "./call-api";
import { crossOriginRefusal, isSameOrigin } from "./same-origin";
import { clearTokens, writeTokens } from "./token-cookies";

/** Their responses carry tokens, which must never reach page scripts. */
const withheld = ["/api/v1/auth/sign-in", "/api/v1/auth/refresh"];
const returned = ["content-type", "content-disposition", "content-length", "x-content-type-options", "retry-after"];
const maxBodyBytes = 11 * 1024 * 1024;

const refuse = (status: number, code: string) => NextResponse.json({ statusCode: status, succeeded: false, code, message: null }, { status });

/** Passes "/api/v1/..." on to the API with the user's token attached. */
export async function proxyRoute(request: NextRequest) {
  if (request.method !== "GET" && !isSameOrigin(request)) return crossOriginRefusal();
  const { pathname, search } = request.nextUrl;
  if (!/^\/api\/v1(\/[A-Za-z0-9-]+)+$/.test(pathname) || withheld.includes(pathname.toLowerCase())) return refuse(404, "common.not_found");
  if (Number(request.headers.get("content-length") ?? 0) > maxBodyBytes) return refuse(413, "common.invalid_request");

  const { response, renewed } = await callApi(request, pathname + search);
  const headers = new Headers({ "cache-control": "no-store" });
  for (const name of returned) {
    const value = response.headers.get(name);
    if (value && !(name === "content-length" && response.headers.has("content-encoding"))) headers.set(name, value);
  }
  const result = new NextResponse(response.body, { status: response.status, headers });
  if (renewed) writeTokens(result, renewed);
  if (renewed === null) clearTokens(result);
  return result;
}
