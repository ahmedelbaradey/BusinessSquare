import type { components } from "./schema";

export type FieldError = components["schemas"]["FieldError"];

/** A failure the API described. `message` is already in the user's language. */
export class ApiError extends Error {
  constructor(
    readonly status: number,
    readonly code: string | null,
    message: string,
    readonly fields: FieldError[] = [],
  ) {
    super(message);
    this.name = "ApiError";
  }
}
