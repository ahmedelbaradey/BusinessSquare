const names = { utmSource: "utm_source", utmMedium: "utm_medium", utmCampaign: "utm_campaign" } as const;
const key = "bs_campaign";
const maxLength = 200;
/** Control characters and halves of characters, which the API refuses. A broken link must not cost us the request. */
const unusable = /\p{C}/gu;

export type Campaign = Partial<Record<keyof typeof names, string>>;

/** Keeps where the visitor came from until the browser tab is closed. The first campaign stays (R48). */
export function rememberCampaign(search: string) {
  const params = new URLSearchParams(search);
  const valueOf = (parameter: string) => (params.get(parameter) ?? "").slice(0, maxLength).replace(unusable, "").trim();
  const found = Object.entries(names).map(([name, parameter]) => [name, valueOf(parameter)]).filter(([, value]) => value);
  if (found.length > 0 && !read()) write(JSON.stringify(Object.fromEntries(found)));
}

export const rememberedCampaign = (): Campaign => JSON.parse(read() ?? "{}");

// Some browsers refuse storage altogether. A request without its campaign is better than no request.
function read() {
  try {
    return sessionStorage.getItem(key);
  } catch {
    return null;
  }
}

function write(value: string) {
  try {
    sessionStorage.setItem(key, value);
  } catch {}
}
