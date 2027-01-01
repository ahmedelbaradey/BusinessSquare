import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { Alert, Badge, Button } from "@bs/ui";
import { permissions } from "@/shared/permissions";
import { useErrorText } from "@/shared/use-error-text";
import { useText } from "@/shared/use-text";
import { publicationTone } from "../unit-status-tones";
import { usePublishUnit } from "./use-publish-unit";
import { useUnpublishUnit } from "./use-unpublish-unit";

/** What the unit still needs before it can be published. */
function whatIsMissing(unit: Schemas["UnitDto"]) {
  if (unit.label !== "Available") return "units.publishHint";
  if (unit.deliveryLevels.length === 0) return "units.deliveryLevelHint";
  return unit.media.some((x) => x.kind === "Image") ? null : "units.photoHint";
}

export function PublicationRow({ unit }: { unit: Schemas["UnitDto"] }) {
  const t = useText();
  const errorText = useErrorText();
  const canPublish = usePermissionIn(permissions.units.publish)(unit.operatorOrganizationId);
  const publish = usePublishUnit(unit.id);
  const unpublish = useUnpublishUnit(unit.id);
  const isPublished = unit.publicationStatus === "Published";
  const missing = whatIsMissing(unit);
  const action = isPublished ? unpublish : publish;
  return (
    <div className="status-row" role="group" aria-label={t("units.publicationStatus")}>
      <div>
        <span>{t("units.publicationStatus")}</span>
        <Badge tone={publicationTone[unit.publicationStatus]}>{t(`publicationStatus.${unit.publicationStatus}`)}</Badge>
        {!isPublished && missing && <span className="field-hint">{t(missing)}</span>}
      </div>
      {canPublish && (
        <Button icon={isPublished ? "hide" : "globe"} disabled={!isPublished && missing !== null} busy={action.isPending} onClick={() => action.mutate({ version: unit.version })}>
          {t(isPublished ? "units.unpublish" : "units.publish")}
        </Button>
      )}
      {action.isError && <Alert>{errorText(action.error)}</Alert>}
    </div>
  );
}
