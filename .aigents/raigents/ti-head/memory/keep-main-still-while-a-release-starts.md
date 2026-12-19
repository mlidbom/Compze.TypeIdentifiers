---
name: keep-main-still-while-a-release-starts
description: "Push nothing to main between fast-forwarding it to a release's SHA and the publish run's start"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 80e9b4ca-604d-4f4f-9bf5-f15c1b6ecc77
  modified: 2026-12-19T15:59:26.140Z
---

Between fast-forwarding main to a release's SHA and the haigent's `C-Release` dispatching `publish.yml`, push nothing
to main, not even a memory commit under `.aigents/`. `publish.yml`'s first job fails unless main's head is exactly the
approved SHA, and a push to main that changes only `.aigents/` starts no CI, so its new head has no passed CI run either.

**Why:** on 2026-12-19 I pushed a memory commit seconds after giving the go for 0.70.1-alpha. The publish run had been
dispatched just before, on the release SHA, so it passed only by luck.

**How to apply:** commit memories locally during a release, and push them once the publish run has passed its
"Require main at the approved commit" step. See [[what-compze-needs-around-a-release]].
