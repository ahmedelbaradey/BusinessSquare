import type { Schemas } from "@bs/api-client";
import { createFormatter, type Locale } from "@bs/localization";
import { Badge, Card, DetailsList } from "@bs/ui";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";
import { FloorPlanLinks } from "./floor-plan-links";
import { SimilarSpaces } from "./similar-spaces";
import { SpaceGallery } from "./space-gallery";
import { spaceTitle } from "./space-title";

export function SpacePage({ locale, space }: { locale: Locale; space: Schemas["PublicUnitDto"] }) {
  const t = textFor(locale);
  const format = createFormatter(locale);
  const title = spaceTitle(locale, space);
  const { property, location } = space;
  const description = locale === "ar" ? space.descriptionAr : space.descriptionEn;
  return (
    <div className="page">
      <header>
        <h1>{title}</h1>
        {property && <p>{format.text(property.name)}{t("list.separator")}<bdi>{property.city}</bdi></p>}
        <Badge tone="good">{t("space.available")}</Badge>
      </header>
      <div className="space-layout">
        <SpaceGallery locale={locale} space={space} title={title} />
        <Card>
          <p className="price">{t("space.priceOnRequest")}</p>
          <LinkButton variant="call" icon="calendar" href={`/${locale}/spaces/${space.id}/viewing`}>
            {t("viewing.title")}
          </LinkButton>
          <p className="field-hint">{t("space.noCommission")}</p>
        </Card>
        <div className="stack">
          {description && <p className="description">{description}</p>}
          <DetailsList
            items={[
              { label: t("space.areaLabel"), value: t("space.area", { area: format.number(space.areaSqm) }) },
              ...(space.deliveryLevels.length === 0 ? [] : [{ label: t("filter.level"), value: space.deliveryLevels.map((x) => t(`deliveryLevel.${x}`)).join(t("list.separator")) }]),
              ...(space.capacity === null ? [] : [{ label: t("space.capacityLabel"), value: format.number(space.capacity) }]),
              ...(location ? [{ label: t("space.building"), value: format.text(location.building) }, { label: t("space.floor"), value: format.number(location.floorNumber) }] : []),
              ...(property ? [{ label: t("space.address"), value: format.text(property.address) }] : []),
            ]}
          />
          <FloorPlanLinks locale={locale} space={space} />
        </div>
      </div>
      <SimilarSpaces locale={locale} id={space.id} />
    </div>
  );
}
