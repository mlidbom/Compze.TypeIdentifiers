---
name: build-tooling-stays-a-copy-per-fproj
description: Magnus declined sharing the C-* commands and release tooling across fprojs; each keeps its own copy
metadata:
  node_type: memory
  type: project
  originSessionId: 80e9b4ca-604d-4f4f-9bf5-f15c1b6ecc77
  modified: 2026-12-19T16:12:23.280Z
---

On 2026-12-19 Magnus declined sharing the C-* commands, `ci.yml`, `publish.yml`, `check_the_release.py` and the code
policies' infrastructure between fprojs as a versioned package: "Drift breaks nothing I know of. How much complexity
and coupling would sharing add while we are doing all we can to eliminate coupling". Topic
[Each fproj carries its own copy of the C-* commands and release tooling](cloyt:topic?id=a135782ca3de4a0781c3f227f1fc8733),
closed as declined. I had argued for it.

**Why:** a shared tool is one more thing upstream of every fproj, with hooks for each fproj's differences, which costs
more than the copies do. A copy that drifts misses an improvement but breaks nothing.

**How to apply:** fix TypeIdentifiers' own copy. Raise sharing again only if the same fix keeps having to be made in
several repositories, and count how often before raising it.
