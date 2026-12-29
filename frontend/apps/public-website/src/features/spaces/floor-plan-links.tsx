import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { Icon } from "@bs/ui";
import { textFor } from "@/shared/text";

/** Floor plans that are documents. The ones that are pictures are in the gallery. */
export function FloorPlanLinks({ locale, space }: { locale: Locale; space: Schemas["PublicUnitDto"] }) {
  const t = textFor(locale);
  return space.files
    .filter((x) => !x.contentType.startsWith("image/"))
    .map((x) => (
      <a key={x.id} className="file-link" href={`/api/v1/public/units/${space.id}/media/${x.id}`} target="_blank" rel="noopener">
        <Icon name="file" />
        {t("space.floorPlan")}
      </a>
    ));
}
