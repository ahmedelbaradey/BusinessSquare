import "@bs/ui/styles.css";
import "./app.css";
import { directionOf, localeCookie, toLocale } from "@bs/localization";
import type { Metadata, Viewport } from "next";
import { cookies } from "next/headers";
import type { ReactNode } from "react";
import { AppProviders } from "@/shared/app-providers";
import { messagesFor } from "@/messages";
import { homeScreen } from "./home-screen";

const currentLocale = async () => toLocale((await cookies()).get(localeCookie)?.value);

export async function generateMetadata(): Promise<Metadata> {
  return { title: messagesFor(await currentLocale())["app.name"], ...homeScreen };
}

export const viewport: Viewport = { themeColor: "#11213e" };

export default async function RootLayout({ children }: { children: ReactNode }) {
  const locale = await currentLocale();
  return (
    <html lang={locale} dir={directionOf(locale)}>
      <body>
        <AppProviders locale={locale}>{children}</AppProviders>
      </body>
    </html>
  );
}
