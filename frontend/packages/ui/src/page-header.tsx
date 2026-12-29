import type { ReactNode } from "react";
import { Icon, type IconName } from "./icon";

type Props = { title: ReactNode; icon?: IconName; subtitle?: ReactNode; actions?: ReactNode };

export const PageHeader = ({ title, icon, subtitle, actions }: Props) => (
  <header className="page-header">
    <div className="page-title">
      {icon && (
        <span className="tile">
          <Icon name={icon} />
        </span>
      )}
      <div>
        <h1>{title}</h1>
        {subtitle && <p>{subtitle}</p>}
      </div>
    </div>
    {actions && <div className="actions">{actions}</div>}
  </header>
);
