import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { ConfirmButton } from "@/shared/confirm-button";
import { DialogButton } from "@/shared/dialog-button";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { EditFloorForm } from "./edit-floor-form";
import { useDeleteFloor } from "./use-delete-floor";

type Props = { property: Schemas["PropertyDto"]; floor: Schemas["FloorDto"] };

export function FloorActions({ property, floor }: Props) {
  const t = useText();
  const { id: propertyId, operatorOrganizationId } = property;
  const remove = useDeleteFloor(propertyId, floor.id);
  const canEdit = usePermissionIn(permissions.properties.edit)(operatorOrganizationId);
  const canAddUnits = usePermissionIn(permissions.units.create)(operatorOrganizationId);
  return (
    <div className="actions">
      {canAddUnits && (
        <LinkButton variant="secondary" icon="plus" href={`/units/new?property=${propertyId}&floor=${floor.id}`}>
          {t("units.create")}
        </LinkButton>
      )}
      {canEdit && (
        <>
          <DialogButton icon="edit" label={t("structure.editFloor")}>{(close) => <EditFloorForm propertyId={propertyId} floor={floor} close={close} />}</DialogButton>
          <ConfirmButton label={t("structure.deleteFloor")} question={t("structure.confirmDeleteFloor", { number: floor.number })} onConfirm={() => remove.mutateAsync()} />
        </>
      )}
    </div>
  );
}
