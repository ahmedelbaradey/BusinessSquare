import { Button } from "@bs/ui";
import { useId, useState, type ReactNode } from "react";
import { useText } from "./use-text";

/** Many filters. A phone hides them behind a button, so the list itself is not pushed off the screen. */
export function FilterPanel({ children }: { children: ReactNode }) {
  const t = useText();
  const id = useId();
  const [isOpen, setIsOpen] = useState(false);
  return (
    <>
      <div className="phone-only">
        <Button variant="secondary" icon="filter" aria-expanded={isOpen} aria-controls={id} onClick={() => setIsOpen(!isOpen)}>
          {t("common.filters")}
        </Button>
      </div>
      <div id={id} className={isOpen ? "filters collapsible open" : "filters collapsible"}>
        {children}
      </div>
    </>
  );
}
