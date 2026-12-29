import { signOut } from "@bs/auth/client";
import { useLocale } from "@bs/localization";
import { Alert, Button } from "@bs/ui";
import { useMutation } from "@tanstack/react-query";
import { useText } from "@/shared/use-text";

export function SignOutButton() {
  const t = useText();
  const { locale } = useLocale();
  const leave = useMutation({ mutationFn: () => signOut(locale), onSuccess: () => window.location.assign("/sign-in") });
  return (
    <>
      {leave.isError && <Alert>{t("session.signOutFailed")}</Alert>}
      <Button variant="secondary" icon="logout" busy={leave.isPending} onClick={() => leave.mutate()}>
        {t("session.signOut")}
      </Button>
    </>
  );
}
