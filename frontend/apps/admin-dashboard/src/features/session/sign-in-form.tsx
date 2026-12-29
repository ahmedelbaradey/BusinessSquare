"use client";

import { safeReturnPath, signIn } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Alert, Button, Field, Input, PageHeader } from "@bs/ui";
import { useSearchParams } from "next/navigation";
import { useApiForm } from "@/shared/use-api-form";
import { useIsReady } from "@/shared/use-is-ready";
import { useRules } from "@/shared/use-rules";
import { useText } from "@/shared/use-text";
import { BrandLogo } from "./brand-logo";
import { LanguageSwitch } from "./language-switch";

export function SignInForm() {
  const t = useText();
  const rules = useRules();
  const { locale } = useLocale();
  const isReady = useIsReady();
  const next = safeReturnPath(useSearchParams().get("next"));
  const form = useApiForm({ email: "", password: "" }, async (values) => {
    await signIn(values, locale);
    window.location.assign(next); // A full load, so nothing read by a previous user survives.
  });

  return (
    <div className="sign-in">
      <header className="topbar">
        <BrandLogo color="red" />
        <LanguageSwitch />
      </header>
      <main>
        <form method="post" onSubmit={form.submit} noValidate>
          <PageHeader icon="login" title={t("session.signIn")} subtitle={t("app.tagline")} />
          {form.formError && <Alert>{form.formError}</Alert>}
          <Field label={t("session.email")} icon="mail" error={form.errorOf("email")} required>
            <Input type="email" autoComplete="username" dir="ltr" {...form.register("email", rules.text(256))} />
          </Field>
          <Field label={t("session.password")} icon="lock" error={form.errorOf("password")} required>
            <Input type="password" autoComplete="current-password" dir="ltr" {...form.register("password", rules.choice)} />
          </Field>
          <Button type="submit" icon="login" busy={form.busy} disabled={!isReady}>
            {t("session.signIn")}
          </Button>
        </form>
      </main>
    </div>
  );
}
