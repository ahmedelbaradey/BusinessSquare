"use client";

import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { LeadDeliveryCard } from "./lead-delivery-card";
import { LeadEmployeeCard } from "./lead-employee-card";
import { LeadRequestCard } from "./lead-request-card";
import { useLead } from "./use-lead";

export function LeadDetailsPage({ id }: { id: string }) {
  return (
    <QueryView query={useLead(id)}>
      {(lead) => (
        <>
          <SectionHeader section="leads" title={<bdi>{lead.name}</bdi>} subtitle={<bdi>{lead.reference}</bdi>} />
          <div className="split">
            <LeadRequestCard lead={lead} />
            <div className="stack">
              <LeadEmployeeCard lead={lead} />
              <LeadDeliveryCard lead={lead} />
            </div>
          </div>
        </>
      )}
    </QueryView>
  );
}
