import { ApiError } from "@bs/api-client";
import { MutationCache, QueryCache, QueryClient } from "@tanstack/react-query";

/** The session ended, here or on another device. */
function leaveWhenSignedOut(error: unknown) {
  if (!(error instanceof ApiError) || error.status !== 401 || window.location.pathname === "/sign-in") return;
  const here = window.location.pathname + window.location.search;
  window.location.assign(`/sign-in?next=${encodeURIComponent(here)}`);
}

export const createQueryClient = () =>
  new QueryClient({
    queryCache: new QueryCache({ onError: leaveWhenSignedOut }),
    mutationCache: new MutationCache({ onError: leaveWhenSignedOut }),
    defaultOptions: {
      queries: { staleTime: 10_000, retry: (count, error) => count < 2 && !(error instanceof ApiError && error.status < 500) },
    },
  });
