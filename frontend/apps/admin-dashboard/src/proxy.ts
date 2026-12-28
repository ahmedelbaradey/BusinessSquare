import { requireSession } from "@bs/auth/middleware";

export default requireSession;

export const config = { matcher: ["/((?!api/|_next/|sign-in|.*\\..*).*)"] };
