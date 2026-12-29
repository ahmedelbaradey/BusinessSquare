import { Icon, type IconName } from "./icon";

export const StatTile = ({ label, value, icon }: { label: string; value: string; icon?: IconName }) => (
  <div className="stat">
    <dt>
      {icon && <Icon name={icon} />}
      {label}
    </dt>
    <dd>{value}</dd>
  </div>
);
