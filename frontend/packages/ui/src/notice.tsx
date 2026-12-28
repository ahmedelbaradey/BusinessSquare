import type { ReactNode } from "react";

/** Says that something worked, also to screen readers. */
export const Notice = ({ children }: { children: ReactNode }) => (
  <p className="notice" role="status">
    {children}
  </p>
);
