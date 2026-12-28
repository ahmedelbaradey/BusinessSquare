import { useCurrentUser, type CurrentUser } from "@bs/auth/client";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { permissions } from "@/shared/permissions";
import { useText } from "@/shared/use-text";

const holds = (permission: string) => (user: CurrentUser) => user.permissions.includes(permission);
const isSuperAdmin = (user: CurrentUser) => user.isSuperAdmin;

const links = [
  { href: "/", text: "nav.dashboard", isShown: holds(permissions.dashboard.view) },
  { href: "/properties", text: "nav.properties", isShown: holds(permissions.properties.view) },
  { href: "/units", text: "nav.units", isShown: holds(permissions.units.view) },
  { href: "/tenants", text: "nav.tenants", isShown: holds(permissions.tenants.view) },
  { href: "/owners", text: "nav.owners", isShown: holds(permissions.owners.view) },
  { href: "/organizations", text: "nav.organizations", isShown: holds(permissions.organizations.view) },
  { href: "/users", text: "nav.users", isShown: isSuperAdmin },
  { href: "/roles", text: "nav.roles", isShown: isSuperAdmin },
] as const;

export function Navigation() {
  const t = useText();
  const pathname = usePathname();
  const user = useCurrentUser();
  const isCurrent = (href: string) => (href === "/" ? pathname === "/" : pathname.startsWith(href));
  return (
    <nav aria-label={t("nav.main")}>
      {links
        .filter((x) => x.isShown(user))
        .map((x) => (
          <Link key={x.href} href={x.href} aria-current={isCurrent(x.href) ? "page" : undefined}>
            {t(x.text)}
          </Link>
        ))}
    </nav>
  );
}
