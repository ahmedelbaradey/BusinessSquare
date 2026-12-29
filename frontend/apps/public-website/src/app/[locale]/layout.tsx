import "@bs/ui/styles.css";
import "../site.css";
import { directionOf, LocaleProvider, locales, toLocale } from "@bs/localization";
import type { Metadata, Viewport } from "next";
import { notFound } from "next/navigation";
import type { ReactNode } from "react";
import { RememberCampaign } from "@/features/campaign/remember-campaign";
import { SiteFooter } from "@/features/site/site-footer";
import { SiteHeader } from "@/features/site/site-header";
import { textFor } from "@/shared/text";

type Props = { children: ReactNode; params: Promise<{ locale: string }> };

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  const name = textFor(toLocale((await params).locale))("site.name");
  return { title: { default: name, template: `%s | ${name}` }, icons: { icon: "/brand/symbol-red.svg" } };
}

export const viewport: Viewport = { themeColor: "#ffffff" };

export default async function SiteLayout({ children, params }: Props) {
  const asked = (await params).locale;
  const locale = locales.find((x) => x === asked);
  if (!locale) notFound();
  return (
    <html lang={locale} dir={directionOf(locale)}>
      <body>
        <LocaleProvider locale={locale}>
          <RememberCampaign />
          <a className="skip-link" href="#main">
            {textFor(locale)("site.skip")}
          </a>
          <SiteHeader locale={locale} />
          <main id="main" tabIndex={-1}>
            {children}
          </main>
          <SiteFooter locale={locale} />
        </LocaleProvider>
      </body>
    </html>
  );
}
