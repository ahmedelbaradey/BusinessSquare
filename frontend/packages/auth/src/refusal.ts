import { NextResponse } from "next/server";

/** An error the portal's own server answers with. It has no message: the page shows one for the code. */
export const refuse = (status: number, code: string) =>
  NextResponse.json({ statusCode: status, succeeded: false, code, message: null }, { status });
