import { NextResponse, type NextRequest } from "next/server";

/** Cookies are sent automatically, so a request that changes something must prove it came from this site. */
export function isSameOrigin(request: NextRequest) {
  const origin = request.headers.get("origin");
  return origin !== null && URL.canParse(origin) && new URL(origin).host === request.headers.get("host");
}

export const crossOriginRefusal = () =>
  NextResponse.json({ statusCode: 403, succeeded: false, code: "common.forbidden", message: null }, { status: 403 });
