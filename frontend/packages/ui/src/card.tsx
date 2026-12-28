import type { ReactNode } from "react";

type Props = { title?: ReactNode; actions?: ReactNode; children: ReactNode };

export const Card = ({ title, actions, children }: Props) => (
  <section className="card">
    {(title || actions) && (
      <header className="card-header">
        <h2>{title}</h2>
        {actions && <div className="actions">{actions}</div>}
      </header>
    )}
    {children}
  </section>
);
