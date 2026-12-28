import { useId } from "react";
import { Checkbox } from "./checkbox";

type Option = { value: string; label: string };
type Props = { label: string; options: Option[]; value: string[]; onChange: (value: string[]) => void; error?: string; hint?: string; required?: boolean };

/** Any number of choices from a list. Values it has no option for are kept. */
export function CheckboxGroup({ label, options, value, onChange, error, hint, required }: Props) {
  const id = useId();
  const note = error ?? hint;
  const toggle = (option: string, chosen: boolean) => onChange(chosen ? [...value, option] : value.filter((x) => x !== option));
  return (
    <fieldset className="checkbox-group" aria-describedby={note ? `${id}-note` : undefined}>
      <legend>
        {label}
        {required && <span aria-hidden="true"> *</span>}
      </legend>
      <div className="choices">
        {options.map((x) => (
          <Checkbox key={x.value} label={x.label} checked={value.includes(x.value)} onChange={(e) => toggle(x.value, e.target.checked)} />
        ))}
      </div>
      {note && (
        <p id={`${id}-note`} className={error ? "field-error" : "field-hint"} role={error ? "alert" : undefined}>
          {note}
        </p>
      )}
    </fieldset>
  );
}
