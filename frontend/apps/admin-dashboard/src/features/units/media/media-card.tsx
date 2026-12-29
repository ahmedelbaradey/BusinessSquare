import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { Card, EmptyState } from "@bs/ui";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { MediaItem } from "./media-item";
import { UploadButton } from "./upload-button";

export function MediaCard({ unit }: { unit: Schemas["UnitDto"] }) {
  const t = useText();
  const canEdit = usePermissionIn(permissions.units.edit)(unit.operatorOrganizationId);
  return (
    <Card
      icon="camera"
      title={t("units.files")}
      actions={
        canEdit && (
          <>
            <UploadButton unitId={unit.id} kind="Image" label={t("units.addImage")} />
            <UploadButton unitId={unit.id} kind="FloorPlan" label={t("units.addFloorPlan")} />
          </>
        )
      }
    >
      {unit.media.length === 0 ? (
        <EmptyState icon="camera" title={t("units.noFiles")} />
      ) : (
        <ul className="media-grid">
          {unit.media.map((x) => (
            <MediaItem key={x.id} unitId={unit.id} media={x} canEdit={canEdit} />
          ))}
        </ul>
      )}
    </Card>
  );
}
