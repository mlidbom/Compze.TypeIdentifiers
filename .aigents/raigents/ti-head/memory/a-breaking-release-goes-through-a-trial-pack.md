---
name: a-breaking-release-goes-through-a-trial-pack
description: "How a breaking TypeIdentifiers release ran on 2026-12-20: trial pack outside the checkout, both heads' ready, Codex haigents leave gh and C-Release to me"
metadata:
  node_type: memory
  type: project
  originSessionId: a9b8ddbc-9765-45be-8f6a-732485a43ba7
  modified: 2026-12-20T13:54:50.350Z
---

How the breaking release of Compze.TypeIdentifiers 0.72.0-alpha ran on 2026-12-20, and worked:

- **Trial pack outside the checkout:** the haigent runs `C-Pack` once the public API is final, and copies
  `artifacts/packages` to a folder under its `$env:TEMP`. No other fproj may load a file in our checkout. I send the
  folder and versions to infra-head and compze-head. The trial versions carry the pre-prepare version with a `.dev.`
  suffix, so they sort above the last release.
- **The go waits for "ready" from each head the release breaks,** each verified in its own CI against the trial
  (Compze.Infrastructure's, then Compze's against both trials). Then I fast-forward main and run `C-Release`.
- **Order:** TypeIdentifiers, then Compze.Infrastructure (its Compze.Internals.Serialization reads `ITypeMap`), then
  Compze. cloyt-head, deskmancer-head and jastudio-head hold until compze-head's notice names what to raise together.
- **A Codex haigent can't run `gh` or publish:** it sends the pushed SHA; I run `gh workflow run ci.yml --ref <branch>`
  and send it the run id for `C-Verify-ReleaseCommit -RunId`; on the go I run `C-Release -Commit <SHA>` from the main
  checkout and send it the publish run, and it checks the feed.
- **A change after the trial that changes no member's shape** needs only a check that the heads don't hit it, not a new
  "ready".

**Why:** a consumer on the new core with Infrastructure's old packages fails at run time with a missing member.

**How to apply:** run every breaking release this way. See [[what-compze-needs-around-a-release]] and
[[keep-main-still-while-a-release-starts]].
