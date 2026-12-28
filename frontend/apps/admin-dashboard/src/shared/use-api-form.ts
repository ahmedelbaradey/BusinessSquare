import { ApiError } from "@bs/api-client";
import { useState } from "react";
import { get, useForm, type DefaultValues, type FieldError, type FieldValues, type Path, type PathValue } from "react-hook-form";
import { useErrorText } from "./use-error-text";

/**
 * A form whose field names match the API's, so the errors it returns land on the right fields.
 * Anything that is not about one field becomes `formError`.
 */
export function useApiForm<T extends FieldValues>(defaultValues: DefaultValues<T>, save: (values: T) => Promise<unknown>) {
  const form = useForm<T>({ defaultValues });
  const errorText = useErrorText();
  const [formError, setFormError] = useState<string | null>(null);

  const showError = (error: unknown, values: T) => {
    const fields = error instanceof ApiError ? error.fields : [];
    const known = fields.filter((x) => get(values, x.field) !== undefined);
    for (const x of known) form.setError(x.field as Path<T>, { message: x.message });
    const others = fields.filter((x) => !known.includes(x)).map((x) => `${x.field}: ${x.message}`);
    if (known.length === 0 || others.length > 0) setFormError(others.join(" ") || errorText(error));
  };

  const submit = form.handleSubmit(async (values) => {
    setFormError(null);
    try {
      await save(values as T);
    } catch (error) {
      showError(error, values as T);
    }
  });

  return {
    register: form.register,
    submit,
    formError,
    busy: form.formState.isSubmitting,
    errorOf: (name: Path<T>) => (get(form.formState.errors, name) as FieldError | undefined)?.message,
    watch: form.watch,
    /** For controls that are not registered. An error left on one would stop the form from ever being sent again. */
    setValue: <P extends Path<T>>(name: P, value: PathValue<T, P>) => {
      form.clearErrors(name);
      form.setValue(name, value);
    },
  };
}
