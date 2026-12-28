import type { ReactNode } from "react";
import { Icon, type IconName } from "./icon";

type Props = { title?: ReactNode; icon?: IconName; actions?: ReactNode; children: ReactNode };

export const Card = ({ title, icon, actions, children }: Props) => (
  <section className="card">
    {(title || actions) && (
      <header className="card-header">
        <h2>
          {icon && <Icon name={icon} />}
          {title}
        </h2>
        {actions && <div className="actions">{actions}</div>}
      </header>
    )}
    {children}
  </section>
);
