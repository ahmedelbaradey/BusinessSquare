import { useText } from "@/shared/use-text";

/** White on navy or red, red on white. There is no Arabic logo yet, so both languages use this one. */
export function BrandLogo({ color }: { color: "white" | "red" }) {
  const t = useText();
  return <img className="logo" src={`/brand/logo-horizontal-${color}.svg`} alt={t("app.name")} width={273} height={43} />;
}
