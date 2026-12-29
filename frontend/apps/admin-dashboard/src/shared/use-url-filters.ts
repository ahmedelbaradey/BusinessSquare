import { usePathname, useRouter, useSearchParams } from "next/navigation";
import { useEffect, useRef } from "react";

/** Keeps list filters in the address, so Back, reload and shared links show the same list. */
export function useUrlFilters() {
  const router = useRouter();
  const pathname = usePathname();
  const params = useSearchParams();

  // The address follows a moment after a change. Until then a second change has to build on the first one.
  const onItsWay = useRef<string | null>(null);
  const current = params.toString();
  useEffect(() => {
    if (current === onItsWay.current) onItsWay.current = null;
  }, [current]);

  const update = (name: string, value: string) => {
    const next = new URLSearchParams(onItsWay.current ?? current);
    if (value) next.set(name, value);
    else next.delete(name);
    if (name !== "page") next.delete("page");
    onItsWay.current = next.toString() === current ? null : next.toString();
    router.replace(`${pathname}?${next}`, { scroll: false });
  };

  return {
    get: (name: string) => params.get(name) ?? "",
    /** For a filter whose values the API types as a union. An unknown value in the address is ignored. */
    oneOf: <T extends string>(name: string, allowed: readonly T[]) => allowed.find((x) => x === params.get(name)),
    page: Math.max(1, Number.parseInt(params.get("page") ?? "1", 10) || 1),
    update,
  };
}
