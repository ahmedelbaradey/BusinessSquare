import type { Schemas } from "@bs/api-client";
import { createFormatter, type Locale } from "@bs/localization";
import Link from "next/link";
import { DeliveryLevels } from "@/features/spaces/delivery-levels";
import { SpacePhoto } from "@/features/spaces/space-photo";
import { SpacePlace } from "@/features/spaces/space-place";
import { spaceTitle } from "@/features/spaces/space-title";
import { textFor } from "@/shared/text";

/** A large space: its area first, because that is what a large company looks for. */
export function SpaceRow({ locale, space }: { locale: Locale; space: Schemas["PublicUnitListItemDto"] }) {
  const t = textFor(locale);
  return (
    <li className="space-row">
      <p className="area-number">{t("space.area", { area: createFormatter(locale).number(space.areaSqm) })}</p>
      <div className="text">
        <h3>
          <Link href={`/${locale}/spaces/${space.id}`}>{spaceTitle(locale, space)}</Link>
        </h3>
        <ul className="facts">
          <SpacePlace locale={locale} property={space.property} />
          <DeliveryLevels locale={locale} levels={space.deliveryLevels} />
        </ul>
        <p className="price">{t("space.priceOnRequest")}</p>
      </div>
      {space.photoId && (
        <div className="photo">
          <SpacePhoto unitId={space.id} photoId={space.photoId} alt="" sizes="(max-width: 699px) 100vw, 320px" />
        </div>
      )}
    </li>
  );
}
