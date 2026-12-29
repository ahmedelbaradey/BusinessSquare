"use client";

import { usePermission } from "@bs/auth/client";
import { LeadViewingsCard } from "@/features/viewings/lead-viewings-card";
import { PlanOwnViewingForm } from "@/features/viewings/plan-own-viewing-form";
import { permissions } from "@/shared/permissions";
import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { LeadRequestCard } from "./lead-request-card";
import { useMyLead } from "./use-my-lead";

export function MyLeadDetailsPage({ id }: { id: string }) {
  const canPlan = usePermission(permissions.viewings.manageOwn);
  return (
    <QueryView query={useMyLead(id)}>
      {(lead) => (
        <>
          <SectionHeader section="myLeads" title={<bdi>{lead.name}</bdi>} subtitle={<bdi>{lead.reference}</bdi>} />
          <div className="split">
            <LeadRequestCard lead={lead} />
            {canPlan && <LeadViewingsCard scope="mine" leadId={lead.id} planForm={(close) => <PlanOwnViewingForm leadId={lead.id} close={close} />} />}
          </div>
        </>
      )}
    </QueryView>
  );
}
