import type { Schemas } from "@bs/api-client";
import { ConfirmButton } from "@/shared/confirm-button";
import { useText } from "@/shared/use-text";
import { useChangeAgreementStatus } from "./use-change-agreement-status";

type Props = { propertyId: string; agreement: Schemas["OwnershipAgreementDto"] };

export function AgreementActions({ propertyId, agreement }: Props) {
  const t = useText();
  const change = useChangeAgreementStatus(propertyId, agreement.id);
  const moveTo = (status: Schemas["AgreementStatus"]) => () => change.mutateAsync({ status, version: agreement.version });
  if (agreement.status === "Terminated") return "—";
  return (
    <div className="actions">
      {agreement.status === "Draft" && (
        <ConfirmButton variant="secondary" label={t("agreements.activate")} question={t("agreements.confirmActivate", { reference: agreement.referenceNumber })} onConfirm={moveTo("Active")} />
      )}
      <ConfirmButton label={t("agreements.terminate")} question={t("agreements.confirmTerminate", { reference: agreement.referenceNumber })} onConfirm={moveTo("Terminated")} />
    </div>
  );
}
