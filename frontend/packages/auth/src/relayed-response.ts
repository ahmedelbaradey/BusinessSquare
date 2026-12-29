import { NextResponse } from "next/server";

const returned = ["content-type", "content-disposition", "content-length", "x-content-type-options", "retry-after"];

/** The API's answer with only the headers a browser needs. */
export function relayedResponse(response: Response) {
  const headers = new Headers({ "cache-control": "no-store" });
  for (const name of returned) {
    const value = response.headers.get(name);
    if (value && !(name === "content-length" && response.headers.has("content-encoding"))) headers.set(name, value);
  }
  return new NextResponse(response.body, { status: response.status, headers });
}
