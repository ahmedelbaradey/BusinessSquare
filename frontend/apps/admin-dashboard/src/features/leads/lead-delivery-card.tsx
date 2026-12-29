import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Card } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { ChooseContactForm } from "./choose-contact-form";
import { DeliveryBadge } from "./delivery-badge";
import { SendLeadNowButton } from "./send-lead-now-button";

/** Whether the CRM knows about the request, and what to do when it does not. */
export function LeadDeliveryCard({ lead }: { lead: Schemas["LeadDto"] }) {
  const t = useText();
  const { format } = useLocale();
  const canManage = usePermission(permissions.leads.manage);
  return (
    <Card icon="sync" title={t("leads.sync")}>
      <div>
        <DeliveryBadge status={lead.delivery} />
      </div>
      {lead.deliveryProblem && <p>{t(`leadProblem.${lead.deliveryProblem}`)}</p>}
      {lead.deliveryProblem && lead.nextTryAt && <p>{t("leads.nextTry", { time: format.dateTime(lead.nextTryAt) })}</p>}
      {lead.delivery === "NeedsContactChoice" && <p>{t("leads.contactQuestion")}</p>}
      {canManage && lead.delivery === "NeedsContactChoice" && (
        <div className="actions">
          <DialogButton icon="user" variant="primary" label={t("leads.chooseContact")}>
            {(close) => <ChooseContactForm leadId={lead.id} close={close} />}
          </DialogButton>
        </div>
      )}
      {canManage && lead.deliveryProblem && <SendLeadNowButton leadId={lead.id} />}
    </Card>
  );
}
