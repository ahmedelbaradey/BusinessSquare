import type { Locale } from "@bs/localization";
import Link from "next/link";
import { textFor } from "@/shared/text";

export function SiteFooter({ locale }: { locale: Locale }) {
  const t = textFor(locale);
  return (
    <footer className="site-footer">
      <img src="/brand/logo-horizontal-white.svg" alt="" width={190} height={36} />
      <Link href={`/${locale}/spaces`}>{t("spaces.title")}</Link>
      <Link href={`/${locale}/space-request`}>{t("spaceRequest.title")}</Link>
    </footer>
  );
}
