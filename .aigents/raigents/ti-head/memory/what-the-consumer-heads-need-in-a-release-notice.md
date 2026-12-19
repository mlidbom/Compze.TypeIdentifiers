---
name: what-the-consumer-heads-need-in-a-release-notice
description: "What cloyt-head, deskmancer-head and jastudio-head asked for on 2026-12-19, for TypeIdentifiers release notices"
metadata:
  node_type: memory
  type: project
  originSessionId: d681e208-c276-4a55-80d6-e3647c6fc291
  modified: 2026-12-19T15:10:41.943Z
---

Agreed on 2026-12-19. All three raise their pins of the family together with Compze, to the version that Compze's
release notice names. I tell them before each of my releases.

**Every notice of a release with code changes:**
- **Name each break, and say how a consumer moves past it,** as di-head's notices do. Cloyt's moving haigent works from
  that.
- **List run-time behaviour changes apart from API changes,** above all any change to what is written, such as a
  type identifier stored differently. JAStudio stores its notes as JSON through Compze's serializer.

**Per consumer:**
- **cloyt-head:** no release waits for Cloyt. Its exact pins protect it until it moves.
- **jastudio-head:** what is written matters most. A release with no code change needs no notice.
- **deskmancer-head:** uses the type identifiers only in two test channels whose ends always come from one build.
  Nothing persisted depends on them, so it needs no lead time beyond Compze's.

**Why:** a change to what the serializer writes breaks stored data silently. A break that comes without a way past it
leaves each consumer to work the move out alone.

**How to apply:** write every release notice to this checklist. See [[what-compze-needs-around-a-release]].
