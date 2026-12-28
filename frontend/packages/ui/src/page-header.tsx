import type { ReactNode } from "react";

type Props = { title: ReactNode; subtitle?: ReactNode; actions?: ReactNode };

export const PageHeader = ({ title, subtitle, actions }: Props) => (
  <header className="page-header">
    <div>
      <h1>{title}</h1>
      {subtitle && <p>{subtitle}</p>}
    </div>
    {actions && <div className="actions">{actions}</div>}
  </header>
);
