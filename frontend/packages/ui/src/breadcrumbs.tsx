import type { ReactNode } from "react";
import { Icon } from "./icon";

type Props = { label: string; parent: ReactNode; current: ReactNode };

/** The way back to the list a page belongs to. */
export const Breadcrumbs = ({ label, parent, current }: Props) => (
  <nav className="breadcrumbs" aria-label={label}>
    {parent}
    <Icon name="chevron" />
    <span aria-current="page">{current}</span>
  </nav>
);
