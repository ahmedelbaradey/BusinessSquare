import { Alert, Button, Field, Input, Select, Textarea, useIsReady } from "@bs/ui";
import { useText } from "@/shared/use-text";
import { useSendViewing } from "./use-send-viewing";

type Props = { unitId: string; onReceived: (reference: string) => void };

export function ViewingForm({ unitId, onReceived }: Props) {
  const t = useText();
  const isReady = useIsReady();
  const { submit, busy, problem, errorOf, form } = useSendViewing(unitId, onReceived);
  return (
    <form ref={form} className="stack" method="post" onSubmit={submit} noValidate>
      <header>
        <h1>{t("viewing.title")}</h1>
        <p>{t("viewing.intro")}</p>
      </header>
      {problem && <Alert>{problem}</Alert>}
      <div className="form-grid">
        <Field label={t("viewing.name")} icon="user" error={errorOf("name")} required>
          <Input name="name" autoComplete="name" maxLength={200} aria-required />
        </Field>
        <Field label={t("viewing.phone")} icon="phone" error={errorOf("phone")} required>
          <Input name="phone" type="tel" autoComplete="tel" dir="ltr" maxLength={40} aria-required />
        </Field>
        <Field label={t("viewing.company")} icon="case" error={errorOf("company")}>
          <Input name="company" autoComplete="organization" maxLength={200} />
        </Field>
        <Field label={t("viewing.email")} icon="mail" error={errorOf("email")}>
          <Input name="email" type="email" autoComplete="email" dir="ltr" maxLength={256} />
        </Field>
        <Field label={t("viewing.teamSize")} icon="users" error={errorOf("teamSize")}>
          <Input name="teamSize" type="number" inputMode="numeric" min={1} max={10_000} step={1} />
        </Field>
        <Field label={t("viewing.moveInDate")} icon="calendar" error={errorOf("moveInDate")}>
          <Input name="moveInDate" type="date" />
        </Field>
        <Field label={t("viewing.contactBy")} icon="phone" error={errorOf("contactBy")}>
          <Select name="contactBy" options={(["WhatsApp", "PhoneCall"] as const).map((x) => ({ value: x, label: t(`contactMethod.${x}`) }))} />
        </Field>
        <Field label={t("viewing.notes")} icon="edit" error={errorOf("notes")} wide>
          <Textarea name="notes" maxLength={2000} />
        </Field>
      </div>
      <p className="field-hint">{t("viewing.privacy")}</p>
      <div className="actions">
        <Button type="submit" className="call" busy={busy} disabled={!isReady}>
          {t("viewing.send")}
        </Button>
      </div>
    </form>
  );
}
