import { usePathname, useRouter } from "next/navigation";
import { startTransition, useOptimistic } from "react";
import { searchFor, type Filters } from "./filters";

/** The list follows a moment after a choice. Until then the next choice builds on the last one, not on the list. */
export function useChosenFilters(filters: Filters) {
  const router = useRouter();
  const pathname = usePathname();
  const [chosen, setChosen] = useOptimistic(filters);
  const choose = (name: keyof Filters, value: string | undefined) =>
    startTransition(() => {
      const next = { ...chosen, page: 1, [name]: value || undefined } as Filters;
      setChosen(next);
      router.push(pathname + searchFor(next), { scroll: false });
    });
  return { chosen, choose };
}
