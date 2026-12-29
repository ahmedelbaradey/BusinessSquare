"use client";

import { useLocale } from "@bs/localization";
import { LinkButton } from "@/shared/link-button";
import { useText } from "@/shared/use-text";

export default function NotFound() {
  const t = useText();
  const { locale } = useLocale();
  return (
    <div className="page">
      <h1>{t("missing.title")}</h1>
      <p>{t("missing.text")}</p>
      <div className="actions">
        <LinkButton href={`/${locale}/spaces`}>{t("spaces.title")}</LinkButton>
      </div>
    </div>
  );
}
