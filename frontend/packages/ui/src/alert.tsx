import type { ReactNode } from "react";
import { Icon } from "./icon";

export const Alert = ({ children }: { children: ReactNode }) => (
  <p className="alert" role="alert">
    <Icon name="alert" />
    <span>{children}</span>
  </p>
);
