import type { ReactNode } from "react";

export const Alert = ({ children }: { children: ReactNode }) => (
  <p className="alert" role="alert">
    {children}
  </p>
);
