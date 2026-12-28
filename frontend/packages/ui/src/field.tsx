import { cloneElement, useId, type ReactElement } from "react";

type Control = ReactElement<{ id?: string; "aria-invalid"?: boolean; "aria-describedby"?: string }>;
type Props = { label: string; error?: string; hint?: string; required?: boolean; wide?: boolean; children: Control };

/** Ties a control to its label, hint and error for sighted and screen-reader users alike. */
export function Field({ label, error, hint, required, wide, children }: Props) {
  const id = useId();
  const note = error ?? hint;
  return (
    <div className={wide ? "field wide" : "field"}>
      <label htmlFor={id}>
        {label}
        {required && <span aria-hidden="true"> *</span>}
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
