"use client";

import { usePermission } from "@bs/auth/client";
import { LeadViewingsCard } from "@/features/viewings/lead-viewings-card";
import { PlanViewingForm } from "@/features/viewings/plan-viewing-form";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { LeadDeliveryCard } from "./lead-delivery-card";
import { LeadEmployeeCard } from "./lead-employee-card";
import { LeadRequestCard } from "./lead-request-card";
import { useLead } from "./use-lead";

export function LeadDetailsPage({ id }: { id: string }) {
  const canSeeViewings = usePermission(permissions.viewings.view);
  const canPlan = usePermission(permissions.viewings.manage);
  return (
    <QueryView query={useLead(id)}>
      {(lead) => (
        <>
          <SectionHeader section="leads" title={<bdi>{lead.name}</bdi>} subtitle={<bdi>{lead.reference}</bdi>} />
          <div className="split">
            <LeadRequestCard lead={lead} />
            <div className="stack">
              <LeadEmployeeCard lead={lead} />
              {canSeeViewings && <LeadViewingsCard scope="all" leadId={lead.id} planForm={canPlan ? (close) => <PlanViewingForm lead={lead} close={close} /> : undefined} />}
              <LeadDeliveryCard lead={lead} />
            </div>
          </div>
        </>
      )}
    </QueryView>
  );
}
