import { Icon, type IconName } from "@bs/ui";
import Link from "next/link";
import type { ReactNode } from "react";

type Props = { href: string; variant?: "primary" | "secondary" | "call"; icon?: IconName; children: ReactNode };

/** "call" is for the one thing a page wants a visitor to do. */
export const LinkButton = ({ href, variant = "primary", icon, children }: Props) => (
  <Link href={href} className={`button ${variant}`}>
    {icon && <Icon name={icon} />}
    {children}
  </Link>
);
