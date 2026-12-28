import type { ComponentProps } from "react";

export const Input = (props: ComponentProps<"input">) => <input className="control" {...props} />;
export const Textarea = (props: ComponentProps<"textarea">) => <textarea className="control" rows={3} {...props} />;

type Option = { value: string; label: string };
type SelectProps = ComponentProps<"select"> & { options: Option[]; placeholder?: string };

export const Select = ({ options, placeholder, ...rest }: SelectProps) => (
  <select className="control" {...rest}>
    {placeholder !== undefined && <option value="">{placeholder}</option>}
    {options.map((x) => (
      <option key={x.value} value={x.value}>
        {x.label}
      </option>
    ))}
  </select>
);
