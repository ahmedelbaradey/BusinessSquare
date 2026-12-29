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
  // The homepage is still to come. Until then the site opens with its spaces.
  redirects: async () => [
    { source: "/", destination: `/${defaultLocale}/spaces`, permanent: false },
    { source: `/:locale(${locales.join("|")})`, destination: "/:locale/spaces", permanent: false },
  ],
};

export default config;
