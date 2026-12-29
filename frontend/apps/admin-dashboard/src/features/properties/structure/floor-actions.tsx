import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { ConfirmButton } from "@/shared/confirm-button";
import { DialogButton } from "@/shared/dialog-button";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { EditFloorForm } from "./edit-floor-form";
import { useDeleteFloor } from "./use-delete-floor";

type Props = { propertyId: string; floor: Schemas["FloorDto"] };

export function FloorActions({ propertyId, floor }: Props) {
  const t = useText();
  const remove = useDeleteFloor(propertyId, floor.id);
  const canEdit = usePermission(permissions.properties.edit);
  const canAddUnits = usePermission(permissions.units.create);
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
