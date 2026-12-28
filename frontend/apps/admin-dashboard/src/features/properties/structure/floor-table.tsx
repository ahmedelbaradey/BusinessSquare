import type { Schemas } from "@bs/api-client";
import { useLocale } from "@bs/localization";
import { DataTable } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { FloorActions } from "./floor-actions";

type Props = { propertyId: string; floors: Schemas["FloorDto"][]; caption: string };

export function FloorTable({ propertyId, floors, caption }: Props) {
  const t = useText();
  const { format } = useLocale();
  return (
    <DataTable
      caption={caption}
      rows={floors}
      rowKey={(x) => x.id}
      columns={[
        { header: t("structure.floorNumber"), icon: "floor", keepsHeading: true, cell: (x) => format.number(x.number) },
        { header: t("structure.grossArea"), icon: "size", cell: (x) => (x.grossAreaSqm === null ? "—" : format.number(x.grossAreaSqm)) },
        { header: t("common.actions"), cell: (x) => <FloorActions propertyId={propertyId} floor={x} /> },
      ]}
    />
  );
}
