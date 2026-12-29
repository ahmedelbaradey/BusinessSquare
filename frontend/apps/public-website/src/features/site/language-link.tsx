"use client";

import { useLocale } from "@bs/localization";
import { Icon } from "@bs/ui";
import { usePathname, useSearchParams } from "next/navigation";

/** The same page in the other language, named in that language. A full load, because the direction of the whole page changes. */
export function LanguageLink() {
  const { locale } = useLocale();
  const pathname = usePathname();
  const search = useSearchParams().toString();
  const other = locale === "ar" ? ({ code: "en", name: "English" } as const) : ({ code: "ar", name: "العربية" } as const);
  const path = pathname.replace(/^\/[^/]+/, `/${other.code}`);
  return (
    <a className="language-link" href={search ? `${path}?${search}` : path} lang={other.code} hrefLang={other.code}>
      <Icon name="globe" />
      {other.name}
    </a>
  );
}
