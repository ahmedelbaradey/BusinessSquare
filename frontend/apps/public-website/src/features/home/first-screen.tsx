import type { Locale } from "@bs/localization";
import { SpaceRequestLink } from "@/features/space-request/space-request-link";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";

export function FirstScreen({ locale }: { locale: Locale }) {
  const t = textFor(locale);
  return (
    <div className="first-screen">
      <p className="slogan" lang="en" dir="ltr">We Operate Growth</p>
      <h1>{t("home.headline")}</h1>
      <p>{t("home.text")}</p>
      <div className="actions">
        <SpaceRequestLink locale={locale} />
        <LinkButton variant="secondary" href={`/${locale}/spaces`}>{t("spaces.title")}</LinkButton>
      </div>
    </div>
  );
}
