"use client";

import { QueryView } from "@/shared/query-view";
import { SectionHeader } from "@/shared/section-header";
import { useViewing } from "./use-viewing";
import { ViewingCard } from "./viewing-card";
import { sectionOf, type ViewingScope } from "./viewing-scope";
import { VisitorCard } from "./visitor-card";

export function ViewingDetailsPage({ scope, id }: { scope: ViewingScope; id: string }) {
  return (
    <QueryView query={useViewing(scope, id)}>
      {(viewing) => (
        <>
          <SectionHeader section={sectionOf[scope]} title={<bdi>{viewing.visitorName}</bdi>} subtitle={<bdi>{viewing.reference}</bdi>} />
          <div className="split">
            <ViewingCard scope={scope} viewing={viewing} />
            <VisitorCard viewing={viewing} />
          </div>
        </>
      )}
    </QueryView>
  );
}
