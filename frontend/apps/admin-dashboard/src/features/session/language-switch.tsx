import { switchLocale, useLocale } from "@bs/localization";
import { Button } from "@bs/ui";

/** Named in the language it switches to, for people who cannot read the current one. */
export function LanguageSwitch() {
  const { locale } = useLocale();
  const other = locale === "ar" ? ({ code: "en", name: "English" } as const) : ({ code: "ar", name: "العربية" } as const);
  return (
    <Button variant="quiet" icon="globe" lang={other.code} onClick={() => switchLocale(other.code)}>
      {other.name}
    </Button>
  );
}
