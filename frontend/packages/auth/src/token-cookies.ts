import type { NextRequest, NextResponse } from "next/server";
import type { AuthTokens } from "./tokens";

export const accessCookie = "bs_access";
export const refreshCookie = "bs_refresh";

/** HttpOnly: page scripts can never read a token. */
const options = (expires: string) => ({
  httpOnly: true,
  sameSite: "lax" as const,
  secure: process.env.NODE_ENV === "production" && process.env.INSECURE_COOKIES !== "true",
  path: "/",
  expires: new Date(expires),
});

export const readTokens = (request: NextRequest) => ({
  access: request.cookies.get(accessCookie)?.value,
  refresh: request.cookies.get(refreshCookie)?.value,
});

export function writeTokens(response: NextResponse, tokens: AuthTokens) {
  response.cookies.set(accessCookie, tokens.accessToken, options(tokens.accessTokenExpiresAt));
  response.cookies.set(refreshCookie, tokens.refreshToken, options(tokens.refreshTokenExpiresAt));
}

export function clearTokens(response: NextResponse) {
  response.cookies.delete(accessCookie);
  response.cookies.delete(refreshCookie);
}
