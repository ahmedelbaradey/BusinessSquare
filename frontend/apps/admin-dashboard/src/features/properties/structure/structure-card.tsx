import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { Card, EmptyState } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { AddBuildingForm } from "./add-building-form";
import { BuildingSection } from "./building-section";

export function StructureCard({ property }: { property: Schemas["PropertyDto"] }) {
  const t = useText();
  const canEdit = usePermissionIn(permissions.properties.edit)(property.operatorOrganizationId);
  return (
    <Card
      icon="floor"
      title={t("structure.title")}
      actions={canEdit && <DialogButton icon="plus" label={t("structure.addBuilding")}>{(close) => <AddBuildingForm propertyId={property.id} close={close} />}</DialogButton>}
    >
      {property.buildings.length === 0 && <EmptyState icon="building" title={t("structure.noBuildings")} />}
      {property.buildings.map((x) => (
        <BuildingSection key={x.id} property={property} building={x} />
      ))}
    </Card>
  );
}
