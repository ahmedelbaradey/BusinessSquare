import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { Alert, Badge, Button } from "@bs/ui";
import { permissions } from "@/shared/permissions";
import { useErrorText } from "@/shared/use-error-text";
import { useText } from "@/shared/use-text";
import { publicationTone } from "../unit-status-tones";
import { usePublishUnit } from "./use-publish-unit";
import { useUnpublishUnit } from "./use-unpublish-unit";

export function PublicationRow({ unit }: { unit: Schemas["UnitDto"] }) {
  const t = useText();
  const errorText = useErrorText();
  const canPublish = usePermissionIn(permissions.units.publish)(unit.operatorOrganizationId);
  const publish = usePublishUnit(unit.id);
  const unpublish = useUnpublishUnit(unit.id);
  const isPublished = unit.publicationStatus === "Published";
  const missing = unit.label !== "Available" ? "units.publishHint" : unit.media.some((x) => x.kind === "Image") ? null : "units.photoHint";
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
