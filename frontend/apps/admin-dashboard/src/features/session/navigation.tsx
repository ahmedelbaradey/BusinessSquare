import { useCurrentUser } from "@bs/auth/client";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";

const links = [
  { href: "/", text: "nav.dashboard", permission: permissions.dashboard.view },
  { href: "/properties", text: "nav.properties", permission: permissions.properties.view },
  { href: "/units", text: "nav.units", permission: permissions.units.view },
  { href: "/owners", text: "nav.owners", permission: permissions.owners.view },
  { href: "/organizations", text: "nav.organizations", permission: permissions.organizations.view },
] as const;

export function Navigation() {
  const t = useText();
  const pathname = usePathname();
  const user = useCurrentUser();
  const isCurrent = (href: string) => (href === "/" ? pathname === "/" : pathname.startsWith(href));
  return (
    <nav aria-label={t("nav.main")}>
      {links
        .filter((x) => user.permissions.includes(x.permission))
        .map((x) => (
          <Link key={x.href} href={x.href} aria-current={isCurrent(x.href) ? "page" : undefined}>
            {t(x.text)}
          </Link>
        ))}
    </nav>
  );
}
