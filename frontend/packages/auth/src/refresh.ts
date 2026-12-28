import { apiBaseUrl } from "./config";
import type { AuthTokens } from "./tokens";

/** How long parallel requests that still hold the old cookie may share one refresh. */
const shareMs = 20_000;
const inFlight = new Map<string, Promise<AuthTokens | null>>();

/** Refresh tokens work once, so simultaneous requests must share the result instead of each trying. */
export function refreshOnce(refreshToken: string, headers: Headers) {
  const running = inFlight.get(refreshToken);
  if (running) return running;
  const started = requestRefresh(refreshToken, headers);
  inFlight.set(refreshToken, started);
  const forget = () => inFlight.delete(refreshToken);
  started.then(() => setTimeout(forget, shareMs).unref(), forget);
  return started;
}

async function requestRefresh(refreshToken: string, incoming: Headers): Promise<AuthTokens | null> {
  const headers = new Headers(incoming);
  headers.set("content-type", "application/json");
  const response = await fetch(`${apiBaseUrl()}/api/v1/auth/refresh`, {
    method: "POST",
    headers,
    body: JSON.stringify({ refreshToken }),
    cache: "no-store",
  });
  if (response.ok) return ((await response.json()) as { data: AuthTokens }).data;
  if (response.status === 401) return null;
  throw new Error(`Refreshing the session failed with ${response.status}`);
}
