import type { Locale } from "@bs/localization";
import { SpaceRequestLink } from "@/features/space-request/space-request-link";
import { textFor } from "@/shared/text";

export function NotListed({ locale }: { locale: Locale }) {
  const t = textFor(locale);
  return (
    <section className="not-listed">
      <div>
        <h2>{t("notListed.title")}</h2>
        <p>{t("notListed.text")}</p>
      </div>
      <SpaceRequestLink locale={locale} />
    </section>
  );
}
