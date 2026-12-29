# Prompts to paste into Claude Code

Paste one at a time. Check the result and save it in Git before the next one.

## 1. Understand and plan (use plan mode)
Read CLAUDE.md, then the files it names. Do not write code yet. Give me: the project structure you propose, the order of work for foundations and phase 1, and every question you need answered first. Start with how the data of separate groups is kept apart ("hybrid multi-tenancy" in spec/open-values.csv), because it must be decided before any table is created.

## 2. Foundations
Set up the project as agreed: the .NET 10 solution with the eight modules, the React workspace with the shared component library from design/, PostgreSQL migrations based on spec/schema.sql, sign-in, roles and scope from spec/permissions.json, the audit log, Arabic and English, and demo data. Add automated tests and write the commands in CLAUDE.md.

## 3. First complete slice
Build one path from start to end: a visitor finds a unit, sends a viewing request, and the Leasing Manager sees it in Admin and assigns it. Use a stand-in for HubSpot. Cover rules R01, R04, R06, R07, R37, R56 and R78, with their tests.

## 4. The rest of phase 1, one part at a time
Build the next part of phase 1: [NAME THE PART]. List its screens from spec/screens.csv and its rules first, then build it with tests. Compare each screen with docs/prototype/index.html in both languages, on phone and desktop.

Parts, in order: space request and search filters; managed badge and building services; units and price ranges; WhatsApp; viewings; offers; internal approvals; contracts and tax; brokers and commissions; dashboard and roles; campaign costs; HubSpot; Zoho Books.

## 5. Check before launch
Review phase 1 against spec/rules.csv and spec/acceptance-tests.csv. Make a table: rule, where it is built, the test that proves it, and what is missing. Then try to read another role's data through the API, for every role.
