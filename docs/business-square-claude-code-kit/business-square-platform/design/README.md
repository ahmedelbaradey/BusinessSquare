# Business Square developer files

Read the developer handoff page first. These files hold the same content in a form you can import.

| File | Use |
|---|---|
| tokens.css, tokens.json | Colors, type, spacing. Import tokens.css before components.css |
| components.css | Styles for the 28 components, plus the card row (bs-car), photos in a card (mini) and page loader (bs-loader), all classes start with bs- |
| assets/ | Logos, brand shape, icons (Lucide, ISC license) |
| app-icons/ | App icons, iPhone launch images, manifest and the HTML lines that connect them |
| i18n/en.json, i18n/ar.json | 1386 interface texts with the same keys in both languages. {0} marks a value |
| spec/*.csv, spec/permissions.json | Screens, rules, status changes, permissions, tests, open values |
| spec/schema.sql, spec/data-structure.csv | The data structure of all three phases for PostgreSQL |

Notes
- Arabic text was written with the design and still needs review by Business Square.
- Demo names, dates and amounts were left out of the text files on purpose.
- Some texts with plurals or conditions exist only in the prototype. Use plural rules for Arabic (zero, one, two, few, many, other).
- Load the fonts Jost, Montserrat and Alexandria. Jost stands in for Futura until a web license exists.
