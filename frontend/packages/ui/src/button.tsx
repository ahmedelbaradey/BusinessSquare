import type { ComponentProps } from "react";
import { Icon, type IconName } from "./icon";

type Props = ComponentProps<"button"> & { variant?: "primary" | "secondary" | "danger" | "quiet"; icon?: IconName; busy?: boolean };

export const Button = ({ variant = "primary", icon, busy = false, type = "button", disabled, className = "", children, ...rest }: Props) => (
  <button type={type} className={`button ${variant} ${className}`} disabled={disabled || busy} aria-busy={busy} {...rest}>
    {icon && <Icon name={icon} />}
    {children}
  </button>
);
