import { NextResponse, type NextRequest } from "next/server";
import { refreshCookie } from "./token-cookies";

/** Sends visitors without a session to the sign-in page. The API still checks every call; this only avoids a useless page. */
export function requireSession(request: NextRequest) {
  if (request.cookies.has(refreshCookie)) return NextResponse.next();
  const signIn = new URL("/sign-in", request.url);
  signIn.searchParams.set("next", request.nextUrl.pathname + request.nextUrl.search);
  return NextResponse.redirect(signIn);
}
