import { iconShapes } from "./icon-shapes";

export type IconName = keyof typeof iconShapes;

/** These point somewhere, so they mirror in Arabic. */
const directional: ReadonlySet<IconName> = new Set<IconName>(["chevron", "login", "logout"]);

/** Always beside a word, so it is hidden from screen readers. */
export const Icon = ({ name }: { name: IconName }) => (
  <svg className={directional.has(name) ? "icon directional" : "icon"} viewBox="0 0 24 24" aria-hidden="true" focusable="false">
    {iconShapes[name]}
  </svg>
);
