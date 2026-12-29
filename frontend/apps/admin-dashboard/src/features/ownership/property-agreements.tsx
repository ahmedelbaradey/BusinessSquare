import { EmptyState } from "@bs/ui";
import { usePropertyNames } from "@/features/properties/use-property-names";
import { QueryView } from "@/shared/query-view";
import { useText } from "@/shared/use-text";
import { AgreementsCard } from "./agreements-card";
import { OwnershipsCard } from "./ownerships-card";

/** Who owns a property and on what terms it is run, for people who may not open the property itself. */
export function PropertyAgreements({ propertyId }: { propertyId: string }) {
  const t = useText();
  return (
    <QueryView query={usePropertyNames({ propertyId })}>
      {({ items: [property] }) =>
        property ? (
          <>
            <OwnershipsCard property={property} />
            <AgreementsCard property={property} />
          </>
        ) : (
          <EmptyState title={t("agreements.noSuchProperty")} />
        )
      }
    </QueryView>
  );
}
