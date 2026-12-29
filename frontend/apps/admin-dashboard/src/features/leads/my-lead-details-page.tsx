"use client";

import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { LeadRequestCard } from "./lead-request-card";
import { useMyLead } from "./use-my-lead";

export function MyLeadDetailsPage({ id }: { id: string }) {
  return (
    <QueryView query={useMyLead(id)}>
      {(lead) => (
        <>
          <SectionHeader section="myLeads" title={<bdi>{lead.name}</bdi>} subtitle={<bdi>{lead.reference}</bdi>} />
          <LeadRequestCard lead={lead} />
        </>
      )}
    </QueryView>
  );
}
