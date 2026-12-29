import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { Card } from "@bs/ui";
import { DialogButton } from "@/shared/dialog-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";
import { AssignLeadForm } from "./assign-lead-form";
import { LeadEmployee } from "./lead-employee";

export function LeadEmployeeCard({ lead }: { lead: Schemas["LeadDto"] }) {
  const t = useText();
  const canManage = usePermission(permissions.leads.manage);
  const hasEmployee = lead.employeeId !== null || lead.proposedEmployeeId !== null;
  return (
    <Card
      icon="users"
      title={t("leads.employee")}
      actions={
        canManage && (
          <DialogButton icon="adduser" variant={hasEmployee ? "secondary" : "primary"} label={t(hasEmployee ? "leads.reassign" : "leads.assign")} title={t("leads.assignTitle")}>
            {(close) => <AssignLeadForm lead={lead} close={close} />}
          </DialogButton>
        )
      }
    >
      <p>
        <LeadEmployee lead={lead} />
      </p>
    </Card>
  );
}
