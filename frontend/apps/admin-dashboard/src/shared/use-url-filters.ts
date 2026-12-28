import { usePathname, useRouter, useSearchParams } from "next/navigation";

/** Keeps list filters in the address, so Back, reload and shared links show the same list. */
export function useUrlFilters() {
  const router = useRouter();
  const pathname = usePathname();
  const params = useSearchParams();

  const update = (name: string, value: string) => {
    const next = new URLSearchParams(window.location.search);
    if (value) next.set(name, value);
    else next.delete(name);
    if (name !== "page") next.delete("page");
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
