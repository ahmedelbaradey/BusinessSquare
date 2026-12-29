import type { ReactNode } from "react";
import { Icon } from "./icon";

/** Says that something worked, also to screen readers. */
export const Notice = ({ children }: { children: ReactNode }) => (
  <p className="notice" role="status">
    <Icon name="check" />
    <span>{children}</span>
  </p>
);
