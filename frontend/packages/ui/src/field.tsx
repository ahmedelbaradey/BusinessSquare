import { cloneElement, useId, type ReactElement } from "react";
import { Icon, type IconName } from "./icon";

type Control = ReactElement<{ id?: string; "aria-invalid"?: boolean; "aria-describedby"?: string }>;
type Props = { label: string; icon?: IconName; error?: string; hint?: string; required?: boolean; wide?: boolean; children: Control };

/** Ties a control to its label, hint and error for sighted and screen-reader users alike. */
export function Field({ label, icon, error, hint, required, wide, children }: Props) {
  const id = useId();
  const note = error ?? hint;
  return (
    <div className={wide ? "field wide" : "field"}>
      <label htmlFor={id}>
        {icon && <Icon name={icon} />}
        <span>
          {label}
          {required && <span aria-hidden="true"> *</span>}
        </span>
      </label>
      {cloneElement(children, { id, "aria-invalid": Boolean(error), "aria-describedby": note ? `${id}-note` : undefined })}
      {note && (
        <p id={`${id}-note`} className={error ? "field-error" : "field-hint"} role={error ? "alert" : undefined}>
          {note}
        </p>
      )}
    </div>
  );
}
