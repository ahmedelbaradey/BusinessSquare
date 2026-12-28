import type { NextRequest } from "next/server";

const passedOn = ["accept-language", "user-agent", "x-forwarded-for", "content-type"];

/** The few browser headers the API needs. Everything else, cookies above all, stays here. */
export function forwardedHeaders(request: NextRequest) {
  const headers = new Headers();
  for (const name of passedOn) {
    const value = request.headers.get(name);
    if (value) headers.set(name, value);
  }
  return headers;
}
