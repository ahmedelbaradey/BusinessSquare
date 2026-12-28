import { NextResponse, type NextRequest } from "next/server";
import { callApi } from "./call-api";
import { crossOriginRefusal, isSameOrigin } from "./same-origin";
import { clearTokens } from "./token-cookies";
import { orUnavailable } from "./unavailable";

/** Ends the session on the server too, so a copied token stops working. */
export const signOutRoute = orUnavailable(async (request: NextRequest) => {
  if (!isSameOrigin(request)) return crossOriginRefusal();
  const { response } = await callApi(request, "/api/v1/auth/sign-out");
  const ended = response.ok || response.status === 401;
  const result = NextResponse.json({ succeeded: ended }, { status: ended ? 200 : 502 });
  if (ended) clearTokens(result);
  return result;
});
