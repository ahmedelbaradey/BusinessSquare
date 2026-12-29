import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";

type Named = Pick<Schemas["PublicUnitDto"], "code" | "type" | "nameAr" | "nameEn">;

/** The name it was given in this language, or else its type, always with its code. */
export function spaceTitle(locale: Locale, { code, type, nameAr, nameEn }: Named) {
  const t = textFor(locale);
  return t("space.title", { name: (locale === "ar" ? nameAr : nameEn) || t(`unitType.${type}`), code });
}
