# Changelog

All notable changes to Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql, named Compze.TypeIdentifiers.Interning.MicrosoftSql up to 0.70.1-alpha, will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.75.0-alpha

No code changes, and stored type ids are unchanged. What changed is what the package requires:

- **Requires Compze.Internals.Sql.MicrosoftSql 0.87.0-alpha (was 0.85.0-alpha) and Compze.DependencyInjection 0.76.0-alpha (was
  0.75.0-alpha).** The changelogs of both apply to this upgrade. If you use Compze.Sql.MicrosoftSql, upgrade it to 0.87.0-alpha
  too, and the container package you use, Compze.DependencyInjection.Autofac or Compze.DependencyInjection.Microsoft, to
  0.76.0-alpha.
- **Upgrade this package and Compze.Internals.Sql.MicrosoftSql together.** Earlier versions of this package throw a
  `TypeLoadException` with Compze.Internals.Sql.MicrosoftSql 0.87.0-alpha, which renames `Commands.SqlCommandParameterExtensions`,
  a class they call, to `Commands.SqlCommandParameterBX`. NuGet doesn't warn of the combination, and it compiles: the interner
  throws when it is used.
- **Breaking for code that passes async work to `IScopeFactoryMI.ExecuteInIsolatedScope`:** since Compze.DependencyInjection
  0.76.0-alpha, that is a compile error, CS0619. Use `IScopeFactoryMI.ExecuteInIsolatedScopeAsync` instead, and await it.

## 0.74.0-alpha

No code changes, and stored type ids are unchanged. What changed is what the package requires:

- **Requires Compze.Internals.Sql.MicrosoftSql 0.85.0-alpha (was 0.83.0-alpha), Compze.DependencyInjection 0.75.0-alpha and
  Compze.Internals.TypeIdentifiers.Interning 0.76.0-alpha.** The changelogs of all three apply to this upgrade. If you use
  Compze.Sql.MicrosoftSql, upgrade it to 0.85.0-alpha too.
- **Breaking for code that names the type of a failed assertion's exception:** those that Compze.Internals.Sql,
  Compze.DependencyInjection and Compze.Threading throw are now the types in `Compze.Internals.Contracts.Exceptions`, no longer
  those in `Compze.Contracts.Exceptions`. A `catch` or a test that names an old type may still compile, and no longer matches.
  Name .NET's `ArgumentException` or `InvalidOperationException` instead, from which the old and the new derive alike.
- **The package no longer brings in Compze.Contracts.** If your code uses Compze.Contracts and got it only through this
  package, reference Compze.Contracts 0.8.0 yourself, or move your code to Compze.Internals.Contracts, whose
  [changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how. The
  two work side by side.

## 0.73.1-alpha

- **Fixed: a process killed while it stored a new type could leave that type refused for good.** The type's id, spelling
  and name are now stored together or not at all, as are the two writes of a type's new name. Before, each write
  committed by itself, so a kill, a lost connection or a failure between them could leave an id without a spelling.
  Each later use of the type then threw "is already recorded under interned id(s) …, but none of their stored spellings
  resolve in this deployment".
- **A database that already has such an id isn't repaired by upgrading.** No caller was ever given the id, so it can be
  deleted. With every application that uses the database stopped, run:

  ```sql
  DELETE FROM TypeNames WHERE TypeId NOT IN (SELECT TypeId FROM TypeStrings);
  DELETE FROM TypeIds WHERE Id NOT IN (SELECT TypeId FROM TypeStrings);
  ```
- **Requires Compze.Internals.Sql.MicrosoftSql 0.83.0-alpha at a minimum,** which requires Compze.Threading 0.32.0.

## 0.73.0-alpha

- **Upgrade this backend together with Compze.Internals.TypeIdentifiers.Interning 0.74.0-alpha.**
  This backend requires the new interner. Older backends fail at run time with the new interner
  because they implement `IInternerWriteSession.CurrentNameOf` instead of `IInternerWriteSession.FindCurrentName`.
- **Breaking renames.** Update direct calls to `ITypeIdInterner.InternedIdsOf` and
  `ITypeIdInterner.LoadedInternedIdsOf` to `ITypeIdInterner.GetInternedIds` and
  `ITypeIdInterner.GetLoadedInternedIds`, respectively. In assembly attributes, replace
  `MapsEveryTypeThatCanBeAValue = true` with `IsExhaustive = true`. Recompile consumers.
  Stored ids and database tables are unchanged.

## 0.72.0-alpha

- **Requires Compze.Internals.Sql.MicrosoftSql 0.81.0-alpha at a minimum,** whose renamed connection pool and session-scoped
  lock members it calls. Its behavior and public API are unchanged. Raise both together: the previous release fails on
  Compze.Internals.Sql 0.81.0-alpha with a `MissingMethodException`, and NuGet doesn't warn of it.

## 0.71.0-alpha

- **Breaking: renamed from Compze.TypeIdentifiers.Interning.MicrosoftSql,** as are its namespaces: `Compze.TypeIdentifiers.Interning.MicrosoftSql` becomes `Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql`,
  and the same for each namespace below it. "Internals" says what it is built for: Compze's components, such as its
  stores, which register it themselves. The type ids it stores, and its tables, are unchanged.
- **Breaking: the interner runs on the container's Compze SQL Server domain database.** `MsSqlTypeIdInterner()` registers it on
  the database that `MsSqlDomainDatabase(...)` of Compze.Sql.MicrosoftSql declares, or a test root's test database of
  Compze.Sql.MicrosoftSql.Testing, and adds its tables to that database's schema. Declare the domain database before calling it. It
  replaces Compze.Internals.Sql.MicrosoftSql's `MsSqlTypeIdInternerOnTheDomainDatabase()`, which Compze.Internals.Sql no longer has.
- **Breaking, removed:** `IMsSqlTypeIdInternerDatabase`, with its `At(connectionString)`, and `MsSqlTypeIdInternerTables.CreationSql`.
- **Builds on Compze.Internals.Sql.MicrosoftSql 0.76.0-alpha of mlidbom/Compze.Internals, at a minimum,** no longer on Compze.TypeIdentifiers.Sql.Common and
  Compze.TypeIdentifiers.Sql.MicrosoftSql, our copies of it, which are no longer released. It requires Compze.DependencyInjection
  0.69.2-alpha at a minimum, as Compze.Internals.Sql does.

## 0.70.1-alpha

- **No code changes: the first release from the type identifiers' own repository,**
  [mlidbom/Compze.TypeIdentifiers](https://github.com/mlidbom/Compze.TypeIdentifiers). The package's links and
  its source link point there; those of 0.70.0-alpha point to Compze's repository.
- **Requires Compze.TypeIdentifiers.Interning at a minimum version, 0.70.1-alpha, no longer at exactly the version it was built
  with.** It uses none of its internals, so a newer one serves it too.

## 0.70.0-alpha

- The interner gets its database from its host: `MsSqlTypeIdInterner()` needs an `IMsSqlTypeIdInternerDatabase` registered, which
  opens a new connection with the settings the interner adds, or `IMsSqlTypeIdInternerDatabase.At(connectionString)`. Compze's
  SQL feature backends register it on the endpoint's domain database. `MsSqlTypeIdInternerTables.CreationSql` gives the interner's tables for a host that creates its
  schema in one batch. It runs on Compze.TypeIdentifiers.Sql.*, copies of Compze.Sql for its own use, no longer on Compze.Sql.

## 0.69.1-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.69.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.68.1-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.68.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.67.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.66.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.65.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

## 0.64.0-alpha

- **Every Compze package now releases at one version, and requires the Compze packages it depends on at exactly that
  version:** each release publishes all of them. Upgrade them together, all to one version: NuGet refuses a mix of
  versions.

## 0.7.1-alpha

- The first sighting of each type spelling and fname is dated by the container's registered `TimeProvider`.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.22.1-alpha (was 0.22.0-alpha), Compze.Sql.MicrosoftSql 0.14.1-alpha (was 0.14.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.7.0-alpha

- **Breaking: built against the packages that mark a bux BX, not CE:** BX marks a bux, our word for beautifying,
  simplifying extensions for another library. They are Compze.Internals.SystemBX 0.37.0-internal, which was
  Compze.Internals.SystemCE, and Compze.SystemBX 0.5.0-beta, which was Compze.SystemCE, with Compze.Unit 0.8.0 and the
  Threading family 0.29.0, released from [mlidbom/Compze.Utilities](https://github.com/mlidbom/Compze.Utilities). What code
  of yours that uses them renames:
  - `using Compze.SystemCE;` for `Unit` becomes `using Compze;`, needed only outside a namespace under `Compze`, and
    `using static Compze.SystemCE.UnitStatics;` becomes `using static Compze.UnitStatics;`.
  - The namespaces `Compze.SystemCE` and `Compze.Internals.SystemCE` become `Compze.SystemBX` and
    `Compze.Internals.SystemBX`, and each `CE` below them `BX`, such as `Compze.Internals.SystemBX.LinqBX`.
  - Their classes' `CE` becomes `BX`: `LazyCE` is `LazyBX`, `StringCE` is `StringBX`, and so on; `IAsyncLockCE` is `IAsyncLock`.
  Their changelogs list each.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.22.0-alpha (was 0.21.0-alpha), Compze.Sql.MicrosoftSql 0.14.0-alpha (was 0.13.14-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.19-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.21.0-alpha (was 0.20.1-alpha), Compze.Sql.MicrosoftSql 0.13.14-alpha (was 0.13.13-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.18-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.20.1-alpha (was 0.20.0-alpha), Compze.Sql.MicrosoftSql 0.13.13-alpha (was 0.13.12-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.17-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.20.0-alpha (was 0.19.1-alpha), Compze.Sql.MicrosoftSql 0.13.12-alpha (was 0.13.11-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.16-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.19.1-alpha (was 0.19.0-alpha), Compze.Sql.MicrosoftSql 0.13.11-alpha (was 0.13.10-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.15-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.19.0-alpha (was 0.18.4-alpha), Compze.Sql.MicrosoftSql 0.13.10-alpha (was 0.13.9-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.14-alpha

- **Internal: its reads of the database run through Compze.Sql.Common's reading operation,** `UseReader` and `ReadRows`, rather than executing a reader inside `UseCommand`, so that a query that takes long until its result begins to arrive says so in the log. Nothing else a consumer of this package sees changed.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.18.4-alpha (was 0.18.3-alpha), Compze.Sql.MicrosoftSql 0.13.9-alpha (was 0.13.8-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.13-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.18.3-alpha (was 0.18.2-alpha), Compze.Sql.MicrosoftSql 0.13.8-alpha (was 0.13.7-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.12-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.18.2-alpha (was 0.18.1-alpha), Compze.Sql.MicrosoftSql 0.13.7-alpha (was 0.13.6-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.11-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.18.1-alpha (was 0.18.0-alpha), Compze.Sql.MicrosoftSql 0.13.6-alpha (was 0.13.5-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.10-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.18.0-alpha (was 0.17.5-alpha), Compze.Sql.MicrosoftSql 0.13.5-alpha (was 0.13.4-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.9-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.5-alpha (was 0.17.4-alpha), Compze.Sql.MicrosoftSql 0.13.4-alpha (was 0.13.3-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.8-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.4-alpha (was 0.17.3-alpha), Compze.Sql.MicrosoftSql 0.13.3-alpha (was 0.13.2-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.7-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.3-alpha (was 0.17.2-alpha), Compze.Sql.MicrosoftSql 0.13.2-alpha (was 0.13.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.6-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.2-alpha (was 0.17.1-alpha), Compze.Sql.MicrosoftSql 0.13.1-alpha (was 0.13.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.5-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.1-alpha (was 0.17.0-alpha), Compze.Sql.MicrosoftSql 0.13.0-alpha (was 0.12.6-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.4-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.17.0-alpha (was 0.16.4-alpha), Compze.Sql.MicrosoftSql 0.12.6-alpha (was 0.12.5-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.3-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.16.4-alpha (was 0.16.3-alpha), Compze.Sql.MicrosoftSql 0.12.5-alpha (was 0.12.4-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.2-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.16.3-alpha (was 0.16.2-alpha), Compze.Sql.MicrosoftSql 0.12.4-alpha (was 0.12.3-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.1-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.16.2-alpha (was 0.16.1-alpha), Compze.Sql.MicrosoftSql 0.12.3-alpha (was 0.12.2-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.6.0-alpha

- **No longer depends on Compze.Abstractions,** which nothing in it uses any more: the times it stores with a type's first sighting are the machine's. Nothing a consumer sees changed.

## 0.5.2-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.16.1-alpha (was 0.16.0-alpha), Compze.Sql.MicrosoftSql 0.12.2-alpha (was 0.12.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.1-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.MicrosoftSql 0.12.1-alpha (was 0.12.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.0-alpha

- **The write lock's sessions come from a driver pool of their own, which the server shows as `Compze type id interner write lock`,** rather than a new session for each write: the lock is released with a command before a session goes back, and a session that may still hold it is thrown away. They were most of the sessions the interner started.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.16.0-alpha (was 0.15.0-alpha), Compze.Sql.MicrosoftSql 0.12.0-alpha (was 0.11.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.19-alpha

- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.11.0-alpha (was 0.10.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.15.0-alpha (was 0.14.0-alpha), Compze.Sql.MicrosoftSql 0.11.0-alpha (was 0.10.12-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.18-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.14.0-alpha (was 0.13.0-alpha), Compze.Sql.MicrosoftSql 0.10.12-alpha (was 0.10.11-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.17-alpha

- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.10.0-alpha (was 0.9.1-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.13.0-alpha (was 0.12.0-alpha), Compze.Sql.MicrosoftSql 0.10.11-alpha (was 0.10.10-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.16-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.12.0-alpha (was 0.11.9-alpha), Compze.Sql.MicrosoftSql 0.10.10-alpha (was 0.10.9-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.15-alpha

- **A write to the type-id tables that fails reports its own failure.** The interner held its write lock on a connection from its pool and released the lock with a command on that connection after the write. When the database server had ended the connection's session during the write, as an administrator or a test database pool resetting the database may, the release failed as well, and its error, "ExecuteNonQuery requires an open and available Connection. The connection's current state is closed.", replaced the write's. Each write now holds the lock on a connection of its own, outside any pool, and closing that connection ends the session, which releases the lock however the write went. So each write opens a connection, which the server shows as `Compze type id interner`'s, and a process has at most one such connection at a time.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.9-alpha (was 0.11.8-alpha), Compze.Sql.MicrosoftSql 0.10.9-alpha (was 0.10.8-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.14-alpha

- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.9.1-alpha (was 0.8.1-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.8-alpha (was 0.11.7-alpha), Compze.Sql.MicrosoftSql 0.10.8-alpha (was 0.10.7-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.13-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.7-alpha (was 0.11.6-alpha), Compze.Sql.MicrosoftSql 0.10.7-alpha (was 0.10.6-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.12-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.6-alpha (was 0.11.5-alpha), Compze.Sql.MicrosoftSql 0.10.6-alpha (was 0.10.5-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.11-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.5-alpha (was 0.11.4-alpha), Compze.Sql.MicrosoftSql 0.10.5-alpha (was 0.10.4-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.10-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.4-alpha (was 0.11.3-alpha), Compze.Sql.MicrosoftSql 0.10.4-alpha (was 0.10.3-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.9-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.3-alpha (was 0.11.2-alpha), Compze.Sql.MicrosoftSql 0.10.3-alpha (was 0.10.2-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.8-alpha

- **Requires newer minor versions of other Compze packages:** Compze.TypeIdentifiers.Interning 0.5.0-alpha (was 0.4.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.2-alpha (was 0.11.1-alpha), Compze.Sql.MicrosoftSql 0.10.2-alpha (was 0.10.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.7-alpha

- Persisted spellings are compared exactly, including case and accents. Distinct CLR types keep distinct database ids regardless of the database's default collation. This applies to existing type tables too.
- Read all stored type identities and spellings on the write connection before the interner assigns a new id, so deployments using different spellings can share the original id. The provider checks that the database granted the write lock before running the write.
- **Requires newer minor versions of other Compze packages:** Compze.TypeIdentifiers.Interning 0.4.0-alpha (was 0.3.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.4.6-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.1-alpha (was 0.11.0-alpha), Compze.Sql.MicrosoftSql 0.10.1-alpha (was 0.10.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.5-alpha

- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.8.0-alpha (was 0.5.2-alpha), Compze.TypeIdentifiers.Interning 0.3.0-alpha (was 0.2.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.11.0-alpha (was 0.10.0-alpha), Compze.Sql.MicrosoftSql 0.10.0-alpha (was 0.9.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.4-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.10.0-alpha (was 0.9.3-alpha), Compze.Sql.MicrosoftSql 0.9.0-alpha (was 0.8.3-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.3-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.9.3-alpha (was 0.9.2-alpha), Compze.Sql.MicrosoftSql 0.8.3-alpha (was 0.8.2-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.2-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.9.2-alpha (was 0.9.1-alpha), Compze.Sql.MicrosoftSql 0.8.2-alpha (was 0.8.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.1-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.Sql.Common 0.9.1-alpha (not required directly before), Compze.Sql.MicrosoftSql 0.8.1-alpha (was 0.8.0-alpha or newer). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.0-alpha

- **Storing a type the database hasn't stored before no longer deadlocks the connection pool.** The interner reads and mints type ids outside the unit of work's transaction, and took its connections from the pool units of work hold their transactions' connections from. A unit of work that held a taggregate's lock and stored a tevent of a new type, while units of work waiting for that lock held every connection of the pool, got no connection, and all of them waited until the pool timed out, 15 s by default: the SQL Server tevent store's deadlock. The interner now takes its connections from a pool of its own on the database, of at most two connections, which the server shows as `Compze type id interner`'s: a database may have two connections more than before.
- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.5.0-alpha (was 0.4.0-alpha), Compze.Sql.MicrosoftSql 0.8.0-alpha (was 0.5.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.3.0-alpha

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.
- **Requires newer minor versions of other Compze packages:** Compze.Abstractions 0.4.0-alpha (was 0.3.0-alpha), Compze.Sql.MicrosoftSql 0.5.0-alpha (was 0.4.0-alpha), Compze.TypeIdentifiers.Interning 0.2.0-alpha (was 0.1.1-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.2.1-alpha

- `MsSqlEndpointPersistence` is gone. The domain-database declaration (`MsSqlDomainDatabase`) lives in `Compze.Sql.MicrosoftSql`, and this package is purely the interner again — the sql-layer features demand `MsSqlTypeIdInterner()` themselves, so interner wiring vanishes from composing layers.
- The package shows only its registrar: every plumbing type is internal, reachable by the Compze packages granted `InternalsVisibleTo` and by nothing else.
- The visibility sweep reaches this package: non-public machinery moves below `_internal`/`_private` namespace sections — the markers that replaced the old `Internal`/`Private` spelling — and types and members are narrowed to the least visibility that compiles.

## 0.2.0-alpha

- `MsSqlEndpointPersistence` is gone. The endpoint-database declaration (`MsSqlEndpointDatabase`) lives in `Compze.Internals.Sql.MicrosoftSql`, and this package is purely the interner again — the sql-layer features demand `MsSqlTypeIdInterner()` themselves, so interner wiring vanishes from composing layers.

## 0.1.0-alpha

- Initial pre-release
