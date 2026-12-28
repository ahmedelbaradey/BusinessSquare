import Link from "next/link";
import type { ReactNode } from "react";

type Props = { href: string; variant?: "primary" | "secondary"; children: ReactNode };

export const LinkButton = ({ href, variant = "primary", children }: Props) => (
  <Link href={href} className={`button ${variant}`}>
    {children}
  </Link>
);
