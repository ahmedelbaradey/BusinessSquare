import { useLocale } from "@bs/localization";
import { Icon } from "@bs/ui";
import { useEffect, useRef } from "react";
import { LinkButton } from "@/shared/link-button";
import { useText } from "@/shared/use-text";

/** `next` says what happens now and ends where the reference follows. */
export function RequestReceived({ next, reference }: { next: string; reference: string }) {
  const t = useText();
  const { locale } = useLocale();
  const heading = useRef<HTMLHeadingElement>(null);
  useEffect(() => heading.current?.focus(), []); // The form it replaces had the focus.
  return (
    <div className="received">
      <Icon name="check" />
      <h1 ref={heading} tabIndex={-1}>
        {t("form.received")}
      </h1>
      <p>
        {next} <strong><bdi>{reference}</bdi></strong>
      </p>
      <LinkButton href={`/${locale}/spaces`}>{t("form.more")}</LinkButton>
    </div>
  );
}
