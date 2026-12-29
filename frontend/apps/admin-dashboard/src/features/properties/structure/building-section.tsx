import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { ConfirmButton } from "@/shared/confirm-button";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { AddFloorForm } from "./add-floor-form";
import { EditBuildingForm } from "./edit-building-form";
import { FloorTable } from "./floor-table";
import { useDeleteBuilding } from "./use-delete-building";

type Props = { property: Schemas["PropertyDto"]; building: Schemas["BuildingDto"] };

export function BuildingSection({ property, building }: Props) {
  const t = useText();
  const { format } = useLocale();
  const propertyId = property.id;
  const remove = useDeleteBuilding(propertyId, building.id);
  const canEdit = usePermissionIn(permissions.properties.edit)(property.operatorOrganizationId);
  const name = format.text({ ar: building.nameAr, en: building.nameEn });
  return (
    <section className="building" aria-label={name}>
      <header>
        <strong>
          {name} <bdi>({building.code})</bdi>
        </strong>
        {canEdit && (
          <div className="actions">
            <DialogButton icon="plus" label={t("structure.addFloor")}>{(close) => <AddFloorForm propertyId={propertyId} buildingId={building.id} close={close} />}</DialogButton>
            <DialogButton icon="edit" label={t("structure.rename")}>{(close) => <EditBuildingForm propertyId={propertyId} building={building} close={close} />}</DialogButton>
            <ConfirmButton label={t("structure.deleteBuilding")} question={t("structure.confirmDeleteBuilding", { name })} onConfirm={() => remove.mutateAsync()} />
          </div>
        )}
      </header>
      {building.floors.length === 0 ? <p>{t("structure.noFloors")}</p> : <FloorTable property={property} floors={building.floors} caption={name} />}
    </section>
  );
}
