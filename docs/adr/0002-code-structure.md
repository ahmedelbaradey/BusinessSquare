# 2. Code structure rules

**Status:** accepted, December 2026. These are strict rules, set by the project owner.

1. A command and its handler live in one folder, which holds nothing else but its validator. The same goes for a query.
2. Validation is a separate class in that folder.
3. Every class has a single responsibility. SOLID applies throughout.
4. One type per file. The file is named after the type and the namespace ends with the folder name.

```
Features/<Aggregate>/Commands/<Name>/<Name>Command.cs, <Name>CommandHandler.cs, <Name>CommandValidator.cs
Features/<Aggregate>/Queries/<Name>/<Name>Query.cs, <Name>QueryHandler.cs, <Name>QueryValidator.cs
Features/<Aggregate>/Dtos      shapes returned by more than one request
Features/<Aggregate>/Common    rules shared by validators
```

Writing and reading are separate classes (`...Writer`, `...Reader`), as are repositories, one per entity.

`ArchitectureTests` checks rules 1, 2 and 4, the module boundaries and the dependency direction. Rule 3 is for review.
`CompletenessTests` fails when a controller action, handler or validator has no unit test, and `EveryEndpointTests` when an
endpoint has no integration test.
