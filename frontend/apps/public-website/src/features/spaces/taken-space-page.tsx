import type { Locale } from "@bs/localization";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";
import { SimilarSpaces } from "./similar-spaces";

/** For a space that was taken, and just the same for one that never was on the website (R03). */
export function TakenSpacePage({ locale, id }: { locale: Locale; id: string }) {
  const t = textFor(locale);
  return (
    <div className="page">
      <header>
        <h1>{t("taken.title")}</h1>
        <p>{t("taken.text")}</p>
      </header>
      <div className="actions">
        <LinkButton href={`/${locale}/spaces`}>{t("taken.others")}</LinkButton>
      </div>
      <SimilarSpaces locale={locale} id={id} />
    </div>
  );
}
