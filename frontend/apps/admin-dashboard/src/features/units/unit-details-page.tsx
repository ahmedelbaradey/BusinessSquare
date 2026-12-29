"use client";

import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { useRouter } from "next/navigation";
import { ConfirmButton } from "@/shared/confirm-button";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { MediaCard } from "./media/media-card";
import { StatusCard } from "./status/status-card";
import { UnitSummaryCard } from "./unit-summary-card";
import { useDeleteUnit } from "./use-delete-unit";
import { useUnit } from "./use-unit";

export function UnitDetailsPage({ id }: { id: string }) {
  const t = useText();
  const { format } = useLocale();
  const router = useRouter();
  const remove = useDeleteUnit(id);
  const canEdit = usePermissionIn(permissions.units.edit);
  const canDelete = usePermissionIn(permissions.units.delete);
  return (
    <QueryView query={useUnit(id)}>
      {(unit) => (
        <>
          <SectionHeader
            section="units"
            title={t("units.title", { code: unit.code })}
            subtitle={format.text(unit.location?.property)}
            actions={
              <>
                {canEdit(unit.operatorOrganizationId) && <LinkButton href={`/units/${id}/edit`} icon="edit">{t("common.edit")}</LinkButton>}
                {canDelete(unit.operatorOrganizationId) && (
                  <ConfirmButton
                    label={t("common.delete")}
                    question={t("units.confirmDelete")}
                    onConfirm={async () => {
                      await remove.mutateAsync();
                      router.push("/units");
                    }}
                  />
                )}
              </>
            }
          />
          <div className="split">
            <div className="stack">
              <UnitSummaryCard unit={unit} />
              <MediaCard unit={unit} />
            </div>
            <StatusCard unit={unit} />
          </div>
        </>
      )}
    </QueryView>
  );
}
