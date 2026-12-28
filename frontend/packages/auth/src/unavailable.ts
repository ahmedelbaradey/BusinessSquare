import type { NextRequest, NextResponse } from "next/server";
import { refuse } from "./refusal";

type Route = (request: NextRequest) => Promise<NextResponse>;

/** Answers "temporarily unavailable" when the API cannot be reached, instead of crashing the route. */
export const orUnavailable = (route: Route): Route => async (request) => {
  try {
    return await route(request);
  } catch (cause) {
    console.error(`${request.method} ${request.nextUrl.pathname} could not reach the API`, cause);
    return refuse(503, "common.service_unavailable");
  }
};
