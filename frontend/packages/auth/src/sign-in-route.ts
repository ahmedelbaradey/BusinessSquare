import { NextResponse, type NextRequest } from "next/server";
import { apiBaseUrl } from "./config";
import { forwardedHeaders } from "./forwarded-headers";
import { crossOriginRefusal, isSameOrigin } from "./same-origin";
import { writeTokens } from "./token-cookies";
import type { AuthTokens } from "./tokens";
import { orUnavailable } from "./unavailable";

/** Signs in with the API and keeps the tokens in cookies. The browser only learns whether it worked. */
export const signInRoute = orUnavailable(async (request: NextRequest) => {
  if (!isSameOrigin(request)) return crossOriginRefusal();
  const response = await fetch(`${apiBaseUrl()}/api/v1/auth/sign-in`, {
    method: "POST",
    headers: forwardedHeaders(request),
    body: await request.text(),
    cache: "no-store",
  });
  const envelope = (await response.json()) as { data?: AuthTokens | null };
  if (!response.ok || !envelope.data) return NextResponse.json(envelope, { status: response.status });

  const result = NextResponse.json({ ...envelope, data: true });
  writeTokens(result, envelope.data);
  return result;
});
