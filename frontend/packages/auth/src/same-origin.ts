import type { NextRequest } from "next/server";
import { refuse } from "./refusal";

/** Cookies are sent automatically, so a request that changes something must prove it came from this site. */
export function isSameOrigin(request: NextRequest) {
  const origin = request.headers.get("origin");
  return origin !== null && URL.canParse(origin) && new URL(origin).host === request.headers.get("host");
}

export const crossOriginRefusal = () => refuse(403, "common.forbidden");
