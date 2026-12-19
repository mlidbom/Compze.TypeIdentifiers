---
name: release-order-and-notice-from-upstream
description: "TypeIdentifiers releases after DI, Threading and Utilities, before Compze; which upstream heads give notice"
metadata:
  node_type: memory
  type: project
  originSessionId: d681e208-c276-4a55-80d6-e3647c6fc291
  modified: 2026-12-19T15:09:53.919Z
---

Release order: DI (and Threading, Utilities) first, then TypeIdentifiers, then Compze. Agreed 2026-12-19.

- **di-head:** a word before any DI release; before a breaking one it waits until my move is ready; tells me when the
  shared feed serves one I use. Recorded on its side in its role and memory (DI main 4a33f29).
- **threading-head:** the same for Compze.Threading and Compze.Threading.Testing.
- **utilities-head:** the same for Contracts, SystemBX, Underscore, Must and the xUnit family. Its rule 010 names
  TypeIdentifiers (Utilities c9ab2191). It also tells me what a release served by the feed means for my code.
- **dbpool-head:** the same for the DbPool packages, which only the interning specs use. It also tells me of each
  release that changes `Compze.DbPool.Service`, so that I can raise CI's pin of the tool.

**Why:** Compze requires DI and the rest at minimum versions, so a TypeIdentifiers built on a newer DI forces Compze to
require that DI too.

**How to apply:** when I release on a newer DI, Threading or Utilities, tell compze-head the minimum it now requires.
Before a breaking upstream release, prepare my move and release right after it, before Compze.
