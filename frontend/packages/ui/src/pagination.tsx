import { Button } from "./button";
import { Icon } from "./icon";

type Labels = { previous: string; next: string; summary: string };
type Props = { page: number; totalPages: number; onChange: (page: number) => void; labels: Labels };

export const Pagination = ({ page, totalPages, onChange, labels }: Props) => (
  <nav className="pagination" aria-label={labels.summary}>
    <span>{labels.summary}</span>
    <div className="actions">
      <Button variant="secondary" disabled={page <= 1} onClick={() => onChange(page - 1)}>
        {labels.previous}
      </Button>
      <Button variant="secondary" disabled={page >= totalPages} onClick={() => onChange(page + 1)}>
        {labels.next}
        <Icon name="chevron" />
      </Button>
    </div>
  </nav>
);
