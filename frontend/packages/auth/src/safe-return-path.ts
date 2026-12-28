/** Only a path on this site, so a crafted link cannot send a user elsewhere after signing in. */
export function safeReturnPath(value: string | null) {
  if (!value?.startsWith("/")) return "/";
  const url = new URL(value, "http://portal.invalid");
  return url.host === "portal.invalid" ? url.pathname + url.search : "/";
}
