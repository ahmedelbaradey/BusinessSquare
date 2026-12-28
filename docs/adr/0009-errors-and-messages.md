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
- **Every expected failure is caught in one place.** `ErrorHandlingMiddleware` hands the exception to the translators. Each
  `IErrorTranslator` knows one kind of failure:

| Translator | Handles | Status |
|---|---|---|
| `ApplicationErrorTranslator` | business rules, not found, conflicts, access, storage unavailable | 422, 404, 409, 403, 503 |
| `FailedResponseTranslator` | failures a handler returned as a response | that response's |
| `ValidationErrorTranslator` | refused input | 422 |
| `RequestErrorTranslator` | unreadable or oversized requests | 400, 413 |
| `DatabaseErrorTranslator` | duplicates, records in use, simultaneous edits, values the database refuses, database down | 409, 422, 503 |

Anything else is a defect: it is logged with its details and answered with 500 and a general message.

## Why handlers have no try/catch

A handler that catches an error and returns normally tells the unit of work that all went well, so half-finished work would
be saved. It would also repeat the same code in every handler. Catch in a handler only to do something about the error, and
then throw a typed exception, as `LocalFileStorage` does.

## Adding an error

1. Add a constant to the matching `...ErrorCodes` class.
2. Add its message to both `.resx` files.
3. Throw the typed exception with that constant, or use it in a validator with `.WithErrorCode(...)`.
