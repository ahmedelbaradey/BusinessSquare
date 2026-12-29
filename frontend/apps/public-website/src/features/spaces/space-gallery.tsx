import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { textFor } from "@/shared/text";
import { SpacePhoto } from "./space-photo";

type Props = { locale: Locale; space: Schemas["PublicUnitDto"]; title: string };

/** Photos and floor plans side by side, to swipe through or to scroll with the arrow keys. */
export function SpaceGallery({ locale, space, title }: Props) {
  const t = textFor(locale);
  const pictures = space.files.filter((x) => x.contentType.startsWith("image/"));
  if (pictures.length === 0) return null;
  return (
    <div className="gallery" role="region" aria-label={t("space.photos")} tabIndex={0}>
      {pictures.map((x, i) => {
        const number = { number: i + 1, count: pictures.length };
        return (
          <figure key={x.id}>
            <SpacePhoto unitId={space.id} photoId={x.id} alt={t(x.kind === "FloorPlan" ? "space.floorPlanAlt" : "space.photoAlt", { title, ...number })} sizes="(max-width: 999px) 100vw, 760px" priority={i === 0} />
            <figcaption>{t("space.photoNumber", number)}</figcaption>
          </figure>
        );
      })}
    </div>
  );
}
