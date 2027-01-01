import { defaultLocale, locales } from "@bs/localization/locale";
import type { NextConfig } from "next";

const securityHeaders = [
  { key: "X-Content-Type-Options", value: "nosniff" },
  { key: "X-Frame-Options", value: "DENY" },
  { key: "Referrer-Policy", value: "strict-origin-when-cross-origin" },
];

const config: NextConfig = {
  transpilePackages: ["@bs/api-client", "@bs/auth", "@bs/localization", "@bs/ui"],
  poweredByHeader: false,
  images: { localPatterns: [{ pathname: "/api/v1/public/units/**" }, { pathname: "/brand/**" }] },
  headers: async () => [{ source: "/:path*", headers: securityHeaders }],
  // A first visit opens in the browser's first language when we have it.
  redirects: async () => [
    ...locales.map((x) => ({ source: "/", has: [{ type: "header" as const, key: "accept-language", value: `${x}([-,;].*)?` }], destination: `/${x}`, permanent: false })),
    { source: "/", destination: `/${defaultLocale}`, permanent: false },
  ],
};

export default config;
