import { Button, Dialog, type IconName } from "@bs/ui";
import { useState, type ReactNode } from "react";

type Props = { label: string; icon?: IconName; title?: string; variant?: "primary" | "secondary" | "quiet"; children: (close: () => void) => ReactNode };

/** A button that opens a form in a dialog. */
export function DialogButton({ label, icon, title = label, variant = "secondary", children }: Props) {
  const [open, setOpen] = useState(false);
  const close = () => setOpen(false);
  return (
    <>
      <Button variant={variant} icon={icon} onClick={() => setOpen(true)}>
        {label}
      </Button>
      {open && (
        <Dialog title={title} onClose={close}>
          {children(close)}
        </Dialog>
      )}
    </>
  );
}
