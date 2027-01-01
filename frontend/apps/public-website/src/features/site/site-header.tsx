import type { Locale } from "@bs/localization";
import Link from "next/link";
import { Suspense } from "react";
import { textFor } from "@/shared/text";
import { LanguageLink } from "./language-link";

export function SiteHeader({ locale }: { locale: Locale }) {
  const t = textFor(locale);
  return (
    <header className="site-header">
      <Link href={`/${locale}`} className="site-logo">
        <img src="/brand/logo-horizontal-red.svg" alt={t("site.name")} width={190} height={36} />
      </Link>
      <nav aria-label={t("site.nav")}>
        <Link href={`/${locale}/spaces`}>{t("spaces.title")}</Link>
        <Link href={`/${locale}/space-request`}>{t("spaceRequest.title")}</Link>
      </nav>
      <Suspense>
        <LanguageLink />
      </Suspense>
    </header>
  );
}
