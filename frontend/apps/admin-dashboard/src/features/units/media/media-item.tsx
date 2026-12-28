import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { ConfirmButton } from "@/shared/confirm-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { useDeleteMedia } from "./use-delete-media";

type Props = { unitId: string; media: Schemas["UnitMediaDto"] };

export function MediaItem({ unitId, media }: Props) {
  const t = useText();
  const remove = useDeleteMedia(unitId, media.id);
  const canEdit = usePermission(permissions.units.edit);
  const href = `/api/v1/units/${unitId}/media/${media.id}`;
  return (
    <li>
      {/* Private files behind the user's session, which next/image cannot fetch. */}
      {media.contentType.startsWith("image/") ? <img src={href} alt={media.fileName} loading="lazy" /> : <span className="document">PDF</span>}
      <div className="caption">
        <a href={href} download={media.fileName}>
          {media.fileName}
        </a>
        <br />
        {t(`mediaKind.${media.kind}`)}
      </div>
      {canEdit && (
        <div className="caption">
          <ConfirmButton label={t("common.delete")} question={t("units.confirmDeleteFile", { name: media.fileName })} onConfirm={() => remove.mutateAsync()} />
        </div>
      )}
    </li>
  );
}
