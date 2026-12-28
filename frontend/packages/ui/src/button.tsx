import type { ComponentProps } from "react";

type Props = ComponentProps<"button"> & { variant?: "primary" | "secondary" | "danger" | "quiet"; busy?: boolean };

export const Button = ({ variant = "primary", busy = false, type = "button", disabled, className = "", children, ...rest }: Props) => (
  <button type={type} className={`button ${variant} ${className}`} disabled={disabled || busy} aria-busy={busy} {...rest}>
    {children}
  </button>
);
