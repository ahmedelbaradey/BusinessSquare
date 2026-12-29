import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { useText } from "@/shared/use-text";

/** The name of a building, floor or unit, with the building it is in. */
export function usePlaceText() {
  const t = useText();
  const { format } = useLocale();
  return ({ coverage, building, floorNumber, unitCode }: Schemas["AgreementPlaceDto"]) => {
    const name = format.text(building);
    if (coverage === "Unit") return t("agreements.unitIn", { unit: unitCode ?? "", building: name });
    if (coverage === "Floor") return t("units.floorOption", { building: name, number: floorNumber ?? "" });
    return name;
  };
}
