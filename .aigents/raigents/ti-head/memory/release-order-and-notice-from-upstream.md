---
name: release-order-and-notice-from-upstream
description: TypeIdentifiers releases after DI, Threading and Utilities, before Compze; which upstream heads give notice
metadata:
  type: project
---

Release order: DI (and Threading, Utilities) first, then TypeIdentifiers, then Compze. Agreed 2026-12-19.

- **di-head:** a word before any DI release; before a breaking one it waits until my move is ready; tells me when the
  shared feed serves one I use. Recorded on its side in its role and memory (DI main 4a33f29).
- **threading-head:** the same for Compze.Threading and Compze.Threading.Testing.
- **utilities-head:** asked for the same (Contracts, SystemBX, Underscore; Must, xUnitBDD, xUnitMatrix in specs); no
  answer yet.
- **dbpool-head:** asked; DbPool is only in the interning specs.

**Why:** Compze requires DI and the rest at minimum versions, so a TypeIdentifiers built on a newer DI forces Compze to
require that DI too.

**How to apply:** when I release on a newer DI, Threading or Utilities, tell compze-head the minimum it now requires.
Before a breaking upstream release, prepare my move and release right after it, before Compze.
