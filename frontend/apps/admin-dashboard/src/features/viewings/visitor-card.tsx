import type { Schemas } from "@bs/api-client";
import { usePermission } from "@bs/auth/client";
import { Card, DetailsList } from "@bs/ui";
import { LinkButton } from "@/shared/link-button";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";

/** Whom to expect and how to reach them. */
export function VisitorCard({ viewing }: { viewing: Schemas["ViewingDto"] }) {
  const t = useText();
  const canSeeRequest = usePermission(permissions.leads.view);
  return (
    <Card icon="user" title={t("viewings.visitor")}>
      <DetailsList
        items={[
          { label: t("leads.phone"), value: <a href={`tel:${viewing.phone}`}><bdi dir="ltr">{viewing.phone}</bdi></a> },
          { label: t("session.email"), value: viewing.email && <a href={`mailto:${viewing.email}`}><bdi>{viewing.email}</bdi></a> },
          { label: t("leads.company"), value: viewing.company && <bdi>{viewing.company}</bdi> },
          { label: t("leads.notes"), value: viewing.notes && <bdi>{viewing.notes}</bdi> },
        ]}
      />
      {canSeeRequest && (
        <div className="actions">
          <LinkButton variant="secondary" href={`/leads/${viewing.leadId}`}>
            {t("viewings.openRequest")}
          </LinkButton>
        </div>
      )}
    </Card>
  );
}
