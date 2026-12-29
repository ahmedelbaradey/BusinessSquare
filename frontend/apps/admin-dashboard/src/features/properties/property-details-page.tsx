"use client";

import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { useRouter } from "next/navigation";
import { AgreementsCard } from "@/features/ownership/agreements-card";
import { OwnershipsCard } from "@/features/ownership/ownerships-card";
import { ConfirmButton } from "@/shared/confirm-button";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useText } from "@/shared/use-text";
import { PropertySummaryCard } from "./property-summary-card";
import { StructureCard } from "./structure/structure-card";
import { useDeleteProperty } from "./use-delete-property";
import { useProperty } from "./use-property";

export function PropertyDetailsPage({ id }: { id: string }) {
  const t = useText();
  const { format } = useLocale();
  const router = useRouter();
  const remove = useDeleteProperty(id);
  const canEdit = usePermissionIn(permissions.properties.edit);
  const canDelete = usePermissionIn(permissions.properties.delete);
  const canSeeOwners = usePermissionIn(permissions.owners.view);
  const canSeeAgreements = usePermissionIn(permissions.agreements.view);
  return (
    <QueryView query={useProperty(id)}>
      {(property) => (
        <>
          <SectionHeader
            section="properties"
            title={format.text({ ar: property.nameAr, en: property.nameEn })}
            subtitle={<bdi>{property.code}</bdi>}
            actions={
              <>
                <LinkButton variant="secondary" icon="door" href={`/units?property=${id}`}>
                  {t("properties.viewUnits")}
                </LinkButton>
                {canEdit(property.operatorOrganizationId) && <LinkButton href={`/properties/${id}/edit`} icon="edit">{t("common.edit")}</LinkButton>}
                {canDelete(property.operatorOrganizationId) && (
                  <ConfirmButton
                    label={t("common.delete")}
                    question={t("properties.confirmDelete")}
                    onConfirm={async () => {
                      await remove.mutateAsync();
                      router.push("/properties");
                    }}
                  />
                )}
              </>
            }
          />
          <PropertySummaryCard property={property} />
          <StructureCard property={property} />
          {canSeeOwners(property.operatorOrganizationId) && <OwnershipsCard property={property} />}
          {canSeeAgreements(property.operatorOrganizationId) && <AgreementsCard property={property} />}
        </>
      )}
    </QueryView>
  );
}
