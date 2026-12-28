"use client";

import { safeReturnPath, signIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Alert, Button, Field, Input } from "@bs/ui";
import { useSearchParams } from "next/navigation";
import { useApiForm } from "@/shared/use-api-form";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { LanguageSwitch } from "./language-switch";

export function SignInForm() {
  const t = useText();
  const rules = useRules();
  const { locale } = useLocale();
  const next = safeReturnPath(useSearchParams().get("next"));
  const form = useApiForm({ email: "", password: "" }, async (values) => {
    await signIn(values, locale);
    window.location.assign(next); // A full load, so nothing read by a previous user survives.
  });

  return (
    <main className="sign-in">
      <div className="sign-in-brand">
        <strong>{t("app.name")}</strong>
        <p>{t("app.tagline")}</p>
      </div>
      <form method="post" onSubmit={form.submit} noValidate>
        <h1>{t("session.signIn")}</h1>
        {form.formError && <Alert>{form.formError}</Alert>}
        <Field label={t("session.email")} error={form.errorOf("email")} required>
          <Input type="email" autoComplete="username" dir="ltr" {...form.register("email", rules.text(256))} />
        </Field>
        <Field label={t("session.password")} error={form.errorOf("password")} required>
          <Input type="password" autoComplete="current-password" dir="ltr" {...form.register("password", rules.choice)} />
        </Field>
        <Button type="submit" busy={form.busy}>
          {t("session.signIn")}
        </Button>
        <LanguageSwitch />
      </form>
    </main>
  );
}
