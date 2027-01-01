import type { Schemas } from "@bs/api-client";
import { createFormatter, type Locale } from "@bs/localization";
import { Badge, Icon } from "@bs/ui";
import Link from "next/link";
import { textFor } from "@/shared/text";
import { DeliveryLevels } from "./delivery-levels";
import { Fact } from "./fact";
import { SpacePhoto } from "./space-photo";
import { SpacePlace } from "./space-place";
import { spaceTitle } from "./space-title";

type Props = { locale: Locale; space: Schemas["PublicUnitListItemDto"] };

export function SpaceCard({ locale, space }: Props) {
  const t = textFor(locale);
  const format = createFormatter(locale);
  return (
    <li className="space-card">
      <div className="photo">
        {space.photoId ? <SpacePhoto unitId={space.id} photoId={space.photoId} alt="" sizes="(max-width: 699px) 100vw, 400px" /> : <Icon name="building" />}
      </div>
      <div className="text">
        <h3>
          <Link href={`/${locale}/spaces/${space.id}`}>{spaceTitle(locale, space)}</Link>
        </h3>
        <ul className="facts">
          <SpacePlace locale={locale} property={space.property} />
          <Fact icon="size">{t("space.area", { area: format.number(space.areaSqm) })}</Fact>
          {space.capacity !== null && <Fact icon="users">{t("space.capacity", { count: format.number(space.capacity) })}</Fact>}
          <DeliveryLevels locale={locale} levels={space.deliveryLevels} />
        </ul>
        <p className="price">{t("space.priceOnRequest")}</p>
        <div>
          <Badge tone="good">{t("space.available")}</Badge>
        </div>
      </div>
    </li>
  );
}
