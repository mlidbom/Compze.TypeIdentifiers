---
name: what-compze-needs-around-a-release
description: "What compze-head agreed to on 2026-12-19, before and after each TypeIdentifiers release"
metadata:
  node_type: memory
  type: project
  originSessionId: d681e208-c276-4a55-80d6-e3647c6fc291
  modified: 2026-12-19T15:58:45.992Z
---

Agreed with compze-head (aigent:82c3c1ed5fbb463ea7d9e649e9e9c8bd) on 2026-12-19. Its handover note is
`raigent_state/ti-handover.md`.

- **Before a release:** tell compze-head, and say whether it breaks anything for Compze or Compze's consumers.
- **A breaking release** is published only once compze-head has Compze's move ready. NuGet's 0.x ranges let a consumer
  mix versions and fail at runtime, as the BX rename of 2026-12-14 did.
- **After the feed serves a release:** tell compze-head. Compze takes it at its next release by raising the family's
  version property in `CompzePackagesFromOtherRepositories.props`.
- **Compze releases name the versions they require** from other repositories, TypeIdentifiers included. Cloyt,
  Deskmancer and JAStudio pin some of the family in their Directory.Packages.props. They raise those pins together with
  Compze, to the version that notice names, as they do for DI.
- **Never grant InternalsVisibleTo to Compze.** Every change to those internals would then be a breaking release for
  Compze. `ITypeMap` lists its types for that reason.
- **Before upgrading Microsoft.Data.SqlClient, or changing `SqlExceptions.MsSql.IsCommandCancellation`,** tell
  compze-head. Compze.Sql.MicrosoftSql has the same hack.

**Why:** Compze's packages require the family at a minimum version, as they do every package from another
repository. That holds from Compze 0.70.1-alpha on (on the feed 2026-12-19 15:31Z); Compze 0.70.0-alpha, the last
release with the family still in its repository, required it exactly at [0.70.0-alpha]. So a consumer on Compze
0.70.1-alpha or later can take a new TI release without waiting for Compze.

**How to apply:** follow this at every release. See also [[release-order-and-notice-from-upstream]].
