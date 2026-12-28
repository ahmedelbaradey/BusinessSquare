import { useMutation, useQueryClient } from "@tanstack/react-query";

/** A write. Counts, lists and details are all derived from the same records, so afterwards everything on screen is read again. */
export function useChange<TInput = void, TResult = unknown>(action: (input: TInput) => Promise<TResult>) {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: action, onSettled: () => queryClient.invalidateQueries() });
}
