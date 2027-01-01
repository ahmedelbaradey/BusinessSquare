import type { Schemas } from "@bs/api-client";
import type { Locale } from "@bs/localization";
import { Button, Field, Select } from "@bs/ui";
import Form from "next/form";
import { areaSteps, deliveryLevels } from "@/features/spaces/filters";
import { SpacePhoto } from "@/features/spaces/space-photo";
import { textFor } from "@/shared/text";

type Props = { locale: Locale; cities: string[]; space?: Schemas["PublicUnitListItemDto"] };

/**
 * The choices of the list, for which it needs no script. Behind them stands the photo of a space that is really offered,
 * until Business Square sends the one of a building. No sample photo ever goes live.
 */
export function SearchPanel({ locale, cities, space }: Props) {
  const t = textFor(locale);
  return (
    <div className={space?.photoId ? "search-panel with-photo" : "search-panel"}>
      {space?.photoId && <SpacePhoto unitId={space.id} photoId={space.photoId} alt="" sizes="100vw" priority />}
      <Form action={`/${locale}/spaces`} role="search" aria-label={t("spaces.title")}>
        <Field label={t("filter.city")} icon="map">
          <Select name="city" placeholder={t("filter.allCities")} options={cities.map((x) => ({ value: x, label: x }))} />
        </Field>
        <Field label={t("filter.area")} icon="size">
          <Select name="area" placeholder={t("filter.anyArea")} options={areaSteps.map((x) => ({ value: x, label: t(`area.${x}`) }))} />
        </Field>
        <Field label={t("filter.level")} icon="key">
          <Select name="level" placeholder={t("filter.anyLevel")} options={deliveryLevels.map((x) => ({ value: x, label: t(`deliveryLevel.${x}`) }))} />
        </Field>
        <Button type="submit" icon="search">{t("spaces.title")}</Button>
      </Form>
    </div>
  );
}
