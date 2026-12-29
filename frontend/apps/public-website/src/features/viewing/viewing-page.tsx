import type { Schemas } from "@bs/api-client";
import { createFormatter, type Locale } from "@bs/localization";
import { Card } from "@bs/ui";
import { SpacePhoto } from "@/features/spaces/space-photo";
import { spaceTitle } from "@/features/spaces/space-title";
import { LinkButton } from "@/shared/link-button";
import { textFor } from "@/shared/text";
import { ViewingRequest } from "./viewing-request";

export function ViewingPage({ locale, space }: { locale: Locale; space: Schemas["PublicUnitDto"] }) {
  const t = textFor(locale);
  const format = createFormatter(locale);
  const photo = space.files.find((x) => x.kind === "Image");
  return (
    <div className="page">
      <div className="split">
        <ViewingRequest unitId={space.id} />
        <Card title={t("viewing.about")}>
          {photo && <div className="photo"><SpacePhoto unitId={space.id} photoId={photo.id} alt="" sizes="(max-width: 999px) 100vw, 400px" /></div>}
          <p><strong>{spaceTitle(locale, space)}</strong></p>
          <p>{t("space.area", { area: format.number(space.areaSqm) })}</p>
          <LinkButton variant="secondary" href={`/${locale}/spaces`}>{t("viewing.another")}</LinkButton>
        </Card>
      </div>
    </div>
  );
}
