import { Button, Dialog, Icon } from "@bs/ui";
import { useState } from "react";
import { useText } from "@/shared/use-text";
import { SectionLink } from "./section-link";
import { SignOutButton } from "./sign-out-button";
import { useVisibleSections } from "./use-visible-sections";

const linksInBar = 3;

/** The bar at the bottom of a phone: the first sections, and a menu with everything else. */
export function PhoneNavigation() {
  const t = useText();
  const [isOpen, setIsOpen] = useState(false);
  const visible = useVisibleSections();
  const close = () => setIsOpen(false);
  return (
    <>
      <nav className="phone-bar" aria-label={t("nav.main")}>
        {visible.slice(0, linksInBar).map((x) => (
          <SectionLink key={x.href} section={x} />
        ))}
        <button type="button" aria-haspopup="dialog" onClick={() => setIsOpen(true)}>
          <Icon name="more" />
          {t("nav.more")}
        </button>
      </nav>
      {isOpen && (
        <Dialog title={t("nav.menu")} onClose={close}>
          <nav className="phone-menu" aria-label={t("nav.menu")}>
            {visible.map((x) => (
              <SectionLink key={x.href} section={x} onClick={close} />
            ))}
          </nav>
          <div className="actions">
            <SignOutButton />
            <Button variant="secondary" icon="close" onClick={close}>
              {t("common.close")}
            </Button>
          </div>
        </Dialog>
      )}
    </>
  );
}
