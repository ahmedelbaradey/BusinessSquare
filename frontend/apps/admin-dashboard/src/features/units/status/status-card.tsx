import type { Schemas } from "@bs/api-client";
import { usePermissionIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Alert, Card } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { useErrorText } from "@/shared/use-error-text";
import { useText } from "@/shared/use-text";
import { availabilityTone, commercialTone, physicalTone } from "../unit-status-tones";
import { BlockUnitForm } from "./block-unit-form";
import { PublicationRow } from "./publication-row";
import { StatusRow } from "./status-row";
import { useChangeAvailability } from "./use-change-availability";
import { useChangeCommercialStatus } from "./use-change-commercial-status";
import { useChangePhysicalStatus } from "./use-change-physical-status";

export function StatusCard({ unit }: { unit: Schemas["UnitDto"] }) {
  const t = useText();
  const errorText = useErrorText();
  const { format } = useLocale();
  const canChangeCondition = usePermissionIn(permissions.units.changeCondition)(unit.operatorOrganizationId);
  const canChangeAvailability = usePermissionIn(permissions.units.changeAvailability)(unit.operatorOrganizationId);
  const physical = useChangePhysicalStatus(unit.id);
  const availability = useChangeAvailability(unit.id);
  const commercial = useChangeCommercialStatus(unit.id);
  const changes = [physical, availability, commercial];
  const busy = changes.some((x) => x.isPending);
  const failed = changes.filter((x) => x.isError).sort((a, b) => b.submittedAt - a.submittedAt)[0];
  const { version } = unit;
  const next = {
    physical: canChangeCondition ? (unit.next?.physical ?? []) : [],
    availability: canChangeAvailability ? (unit.next?.availability ?? []) : [],
    commercial: canChangeAvailability ? (unit.next?.commercial ?? []) : [],
  };
  const isBlocked = unit.availabilityStatus === "Blocked";
  const start = (run: () => void) => () => {
    changes.forEach((x) => x.reset());
    run();
  };
  return (
    <Card icon="flag" title={t("units.statuses")}>
      {failed && <Alert>{errorText(failed.error)}</Alert>}
      <div>
        <StatusRow
          label={t("units.physicalStatus")}
          value={t(`physicalStatus.${unit.physicalStatus}`)}
          tone={physicalTone[unit.physicalStatus]}
          busy={busy}
          moves={next.physical.map((status) => ({ key: status, label: t(`physicalStatus.${status}`), run: start(() => physical.mutate({ status, version })) }))}
        />
        <StatusRow
          label={t("units.availabilityStatus")}
          value={t(`availabilityStatus.${unit.availabilityStatus}`)}
          tone={availabilityTone[unit.availabilityStatus]}
          note={unit.blockedUntil && t("units.blockedNote", { reason: unit.blockReason ?? "", date: format.date(unit.blockedUntil) })}
          busy={busy}
          moves={next.availability
            .filter((status) => status !== "Blocked")
            .map((status) => ({ key: status, label: t(`availabilityStatus.${status}`), run: start(() => availability.mutate({ status, version })) }))}
        >
          {next.availability.includes("Blocked") && (
            <DialogButton label={t(isBlocked ? "units.changeBlock" : "units.block")}>{(close) => <BlockUnitForm unit={unit} close={close} />}</DialogButton>
          )}
        </StatusRow>
        <StatusRow
          label={t("units.commercialStatus")}
          value={t(`commercialStatus.${unit.commercialStatus}`)}
          tone={commercialTone[unit.commercialStatus]}
          busy={busy}
          moves={next.commercial.map((status) => ({ key: status, label: t(`commercialStatus.${status}`), run: start(() => commercial.mutate({ status, version })) }))}
        />
        <PublicationRow unit={unit} />
      </div>
    </Card>
  );
}
