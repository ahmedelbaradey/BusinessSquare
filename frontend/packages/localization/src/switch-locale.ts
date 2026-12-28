import { localeCookie, type Locale } from "./locale";

/** Reloads, so the server renders the page again with the right language and direction. */
export function switchLocale(next: Locale) {
  document.cookie = `${localeCookie}=${next}; path=/; max-age=31536000; samesite=lax`;
  window.location.reload();
}
