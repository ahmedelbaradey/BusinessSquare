# 9. Errors and messages

**Status:** accepted, December 2026

## Decision

Every error answer has a stable code for programs and a message for people, in Arabic or English:

```json
{ "statusCode": 422, "succeeded": false, "code": "unit.not_marketable", "message": "...", "errors": [] }
```

- **Codes** are constants in `BuildingBlocks.Domain/ErrorCodes`. Each is also the key of its message in
  `SharedResources.resx` (English) and `SharedResources.ar.resx` (Arabic). Tests fail when a message is missing or when a
  code is written as text elsewhere.
- **Validators** state rules only. Messages come from the same resources: built-in rules use `validation.*`, and
  `.WithErrorCode(...)` picks a more specific one. Each entry in `errors` names the field, the code and the message.
- **The try/catch is in the application layer, once, around every command and query.** `ErrorHandlingBehavior` is the outermost
  step of the MediatR pipeline. It catches whatever validation, the handler or saving throws, and answers with a failed
  `BaseResponse` whose message is in the caller's language. The kinds of failure are told apart by translators, one class each:

| Translator | Layer | Handles | Status |
|---|---|---|---|
| `ApplicationErrorTranslator` | Application | business rules, not found, conflicts, access, storage unavailable | 422, 404, 409, 403, 503 |
| `ValidationErrorTranslator` | Application | refused input | 422 |
| `DatabaseErrorTranslator` | Infrastructure | duplicates, records in use, simultaneous edits, values the database refuses, database down | 409, 422, 503 |
| `RequestErrorTranslator` | API | unreadable or oversized requests | 400, 413 |

Anything else is a defect: it is logged with its details and answered with 500 and a general message.
`ErrorHandlingMiddleware` does the same for what never reaches the application layer, such as an unreadable request or a missing token.

## Why not a try/catch in each handler

The behavior sits outside the unit of work, so an error has already undone everything when it is caught. A handler that caught
the error itself and returned normally would tell the unit of work that all went well, and half-finished work would be saved.
It would also repeat the same code about sixty times. Catch in a handler or service only to do something about the error, and
then throw a typed exception, as `LocalFileStorage` does.

## Adding an error

1. Add a constant to the matching `...ErrorCodes` class.
2. Add its message to both `.resx` files.
3. Throw the typed exception with that constant, or use it in a validator with `.WithErrorCode(...)`.
