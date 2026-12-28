import type { ReactNode } from "react";

export const DetailsList = ({ items }: { items: { label: string; value: ReactNode }[] }) => (
  <dl className="details">
    {items.map((x) => (
      <div key={x.label}>
        <dt>{x.label}</dt>
        <dd>{x.value ?? "—"}</dd>
      </div>
    ))}
  </dl>
);
