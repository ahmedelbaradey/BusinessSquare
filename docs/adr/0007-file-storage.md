# 7. File storage

**Status:** accepted for development and a single server, December 2026

## Decision

Unit images and floor plans go through a storage interface whose only implementation today writes to local disk. The file's
content, not its name, decides its type. Files are limited to 10 MB each and 30 per unit, and are served only by the API,
after the same access checks as the unit.

## Consequences

The storage folder needs a backup, and the API must run as one instance. An object storage implementation is needed before
scaling out. No provider has been chosen.
