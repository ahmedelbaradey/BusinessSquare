import { ApiError, type FieldError } from "./api-error";

type Envelope = {
  succeeded: boolean;
  code?: string | null;
  message?: string | null;
  data?: unknown;
  errors?: FieldError[];
};
type Result<T extends Envelope> = { data?: T; error?: unknown; response: Response };

/** Takes the data out of the response envelope, or throws an {@link ApiError}. */
export async function unwrap<T extends Envelope>(call: Promise<Result<T>>): Promise<NonNullable<T["data"]>> {
  const { data, error, response } = await call;
  const envelope = (data ?? error) as Envelope | undefined;
  if (response.ok && envelope?.succeeded) return envelope.data as NonNullable<T["data"]>;
  throw new ApiError(response.status, envelope?.code ?? null, envelope?.message ?? "", envelope?.errors ?? []);
}
