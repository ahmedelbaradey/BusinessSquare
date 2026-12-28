import type { ComponentProps } from "react";

export const Checkbox = ({ label, ...rest }: ComponentProps<"input"> & { label: string }) => (
  <label className="checkbox">
    <input type="checkbox" {...rest} />
    {label}
  </label>
);
