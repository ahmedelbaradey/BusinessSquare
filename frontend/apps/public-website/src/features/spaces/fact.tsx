import { Icon, type IconName } from "@bs/ui";
import type { ReactNode } from "react";

export const Fact = ({ icon, children }: { icon: IconName; children: ReactNode }) => (
  <li>
    <Icon name={icon} />
    <span>{children}</span>
  </li>
);
