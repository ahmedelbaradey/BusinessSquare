import { ApiError } from "@bs/api-client";

const post = (path: string, language: string, body?: unknown) =>
  fetch(path, {
    method: "POST",
    headers: { "Content-Type": "application/json", "Accept-Language": language },
    body: JSON.stringify(body ?? {}),
  });

export async function signIn(credentials: { email: string; password: string }, language: string) {
  const response = await post("/api/session/sign-in", language, credentials);
  if (response.ok) return;
  const envelope = await response.json().catch(() => ({}));
  throw new ApiError(response.status, envelope.code ?? null, envelope.message ?? "", envelope.errors ?? []);
}

export async function signOut(language: string) {
  const response = await post("/api/session/sign-out", language);
  if (!response.ok) throw new ApiError(response.status, null, "");
}
