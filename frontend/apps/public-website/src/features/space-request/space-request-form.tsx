import { Field, Input, Select } from "@bs/ui";
import { deliveryLevels } from "@/features/spaces/filters";
import { VisitorForm } from "@/features/visitor-form/visitor-form";
import { useText } from "@/shared/use-text";
import { useSendSpaceRequest } from "./use-send-space-request";

type Props = { cities: string[]; onReceived: (reference: string) => void };

/** The eight questions of rule R55. The cities are suggestions: the visitor may want another one. */
export function SpaceRequestForm({ cities, onReceived }: Props) {
  const t = useText();
  const { errorOf, ...state } = useSendSpaceRequest(onReceived);
  return (
    <VisitorForm title={t("spaceRequest.title")} intro={t("form.intro")} state={state}>
      <Field label={t("spaceRequest.area")} icon="size" error={errorOf("areaSqm")}>
        <Input name="areaSqm" type="number" inputMode="decimal" min={1} step="any" />
      </Field>
      <Field label={t("spaceRequest.location")} icon="map" error={errorOf("city")} hint={t("spaceRequest.locationHint")}>
        <Input name="city" list="cities" maxLength={100} />
      </Field>
      <datalist id="cities">
        {cities.map((x) => (
          <option key={x} value={x} />
        ))}
      </datalist>
      <Field label={t("spaceRequest.employees")} icon="users" error={errorOf("teamSize")}>
        <Input name="teamSize" type="number" inputMode="numeric" min={1} max={10_000} step={1} />
      </Field>
      <Field label={t("spaceRequest.deliveryLevel")} icon="key" error={errorOf("deliveryLevel")}>
        <Select name="deliveryLevel" placeholder={t("filter.anyLevel")} options={deliveryLevels.map((x) => ({ value: x, label: t(`deliveryLevel.${x}`) }))} />
      </Field>
      <Field label={t("form.moveInDate")} icon="calendar" error={errorOf("moveInDate")}>
        <Input name="moveInDate" type="date" />
      </Field>
      <Field label={t("form.company")} icon="case" error={errorOf("company")}>
        <Input name="company" autoComplete="organization" maxLength={200} />
      </Field>
      <Field label={t("form.name")} icon="user" error={errorOf("name")} required>
        <Input name="name" autoComplete="name" maxLength={200} aria-required />
      </Field>
      <Field label={t("form.phone")} icon="phone" error={errorOf("phone")} required>
        <Input name="phone" type="tel" autoComplete="tel" dir="ltr" maxLength={40} aria-required />
      </Field>
    </VisitorForm>
  );
}
