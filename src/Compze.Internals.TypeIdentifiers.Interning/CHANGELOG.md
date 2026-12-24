# Changelog

All notable changes to Compze.Internals.TypeIdentifiers.Interning, named Compze.TypeIdentifiers.Interning up to 0.70.1-alpha, will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.76.0-alpha

No code changes, and stored type ids are unchanged. What changed is what the package requires:

- **Requires exactly Compze.TypeIdentifiers 0.74.0-alpha,** whose
  [changelog](https://github.com/mlidbom/Compze.TypeIdentifiers/blob/main/src/Compze.TypeIdentifiers/CHANGELOG.md) applies: it
  requires Compze.Threading 0.33.0 and Compze.SystemBX 0.8.0-beta.
- **The package no longer brings in Compze.Contracts,** which came with Compze.TypeIdentifiers. If your code uses Compze.Contracts and got it only through this
  package, reference Compze.Contracts 0.8.0 yourself, or move your code to Compze.Internals.Contracts, whose
  [changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how. The
  two work side by side.
- The database backends' 0.73.1-alpha work with it, but still bring in Compze.Contracts. Their 0.74.0-alpha don't.

## 0.75.0-alpha

- **New: `ITypeIdInterner.FindLastKnownName(internedId)`** finds the .NET name last recorded for an interned id, also when
  its type has since been deleted and `ITypeIdInterner.TryGetTypeId` returns false. Use it to tell someone which type
  a stored row was of. It returns null for an id that was never interned.
  - The name is the type's assembly-qualified name without versions, cultures and public key tokens, such as
    `Sales.Order+Line, Sales`. To show it in another form, parse it with `System.Reflection.Metadata.TypeName`,
    which loads no type.
- **Breaking only if you implement `ITypeIdInterner` yourself:** implement the new method.
- **Upgrade this package alone if you like.** The database backends' 0.73.1-alpha work with it, it still requires
  Compze.TypeIdentifiers 0.73.0-alpha exactly, and stored ids and tables are unchanged.

## 0.74.0-alpha

- **Breaking renames.** Update calls and implementations, then recompile.
  - `ITypeIdInterner.InternedIdsOf(typeId)` → `ITypeIdInterner.GetInternedIds(typeId)`
  - `ITypeIdInterner.LoadedInternedIdsOf(typeId)` → `ITypeIdInterner.GetLoadedInternedIds(typeId)`
  - `IInternerWriteSession.CurrentNameOf(typeId)` → `IInternerWriteSession.FindCurrentName(typeId)`
- **Upgrade every database backend to 0.73.0-alpha at the same time.** Older backends fail at run time
  because they lack `IInternerWriteSession.FindCurrentName`. Stored ids and database tables are unchanged.
- **Requires Compze.TypeIdentifiers 0.73.0-alpha exactly.** In your assembly attributes, replace
  `MapsEveryTypeThatCanBeAValue = true` with `IsExhaustive = true`.

## 0.73.0-alpha

- **Requires Compze.TypeIdentifiers 0.72.0-alpha exactly.** It adds `ITypeMap.Assemblies`, the set of assemblies
  the map was built from. If you also use the type map directly, update these **breaking renames** and recompile.
  - `ITypeMap.TypesMappedToAGuidOfTheirOwn` → `ITypeMap.MappedTypes`
  - `ITypeMap.OpenGenericTypesMappedToAGuidOfTheirOwn` → `ITypeMap.MappedOpenGenericTypes`
  - `ITypeMap.TypesOfTheAssembliesDeclaredStableNamed` → `ITypeMap.StableNamedAssemblyTypes`
  - `ITypeMap.KeepsTheNameOf(type)` → `ITypeMap.IsStableNamed(type)`
- **Breaking change in the type map.** Remove calls to `TypeMapBuilder.UseStableNameStrategyForAssemblyContaining<T>()`
  for framework assemblies. Their types are already stable-named and those calls now throw.
- **No migration is needed.** Type ids, their persisted strings, the integers assigned to them and the interner's
  tables are unchanged.

## 0.72.0-alpha

- **Requires Compze.TypeIdentifiers 0.71.0-alpha exactly.** You can now read the mapped GUID from
  `TypeId.Guid` after calling `ITypeIdInterner.GetTypeId`. Stored ids and tables are unchanged.

## 0.71.0-alpha

- **Breaking: renamed from Compze.TypeIdentifiers.Interning,** as are its namespaces: `Compze.TypeIdentifiers.Interning` becomes `Compze.Internals.TypeIdentifiers.Interning`,
  and the same for each namespace below it. "Internals" says what it is built for: Compze's components, such as its
  stores, which register it themselves. The type ids it stores, and its tables, are unchanged.
- **Requires Compze.TypeIdentifiers 0.70.2-alpha exactly,** which grants its internals to the new name. No other changes.

## 0.70.1-alpha

- **No code changes: the first release from the type identifiers' own repository,**
  [mlidbom/Compze.TypeIdentifiers](https://github.com/mlidbom/Compze.TypeIdentifiers). The package's links and
  its source link point there; those of 0.70.0-alpha point to Compze's repository.

## 0.70.0-alpha

- No changes of its own: every release publishes all of Compze's packages.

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

## 0.5.11-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.14.0-alpha (was 0.13.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.10-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.13.0-alpha (was 0.12.2-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.9-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.12.2-alpha (was 0.12.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.8-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.12.1-alpha (was 0.12.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.7-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.12.0-alpha (was 0.11.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.6-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.11.0-alpha (was 0.10.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.5-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.10.0-alpha (was 0.9.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.4-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.9.0-alpha (was 0.8.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.3-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.8.1-alpha (was 0.8.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.2-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.8.0-alpha (was 0.7.0-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.1-alpha

- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.7.0-alpha (was 0.6.1-alpha). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.5.0-alpha

- **Breaking:** Replace `TryGetInternedId(TypeId, out int)` with `IReadOnlyCollection<int> InternedIdsOf(TypeId)`. It returns all known database ids read as that type, including merged types, and an empty collection when none match. `GetOrInternId` always writes with the surviving type’s own spelling. `LoadedInternedIdsOf(TypeId)` returns the possibly incomplete in-memory set without querying, even for an unknown type. `InternedIdsOf` reloads the type and spelling tables on every miss, including repeated lookups of a never-stored type. A retired id first stored by another deployment appears after a lookup of an unknown type or id reloads the interner, or after restart.
- **Requires exact versions of the Compze packages whose internals it uses:** Compze.TypeIdentifiers 0.6.1-alpha (was 0.6.0-alpha or newer). Upgrading to this version upgrades each package listed here to exactly that version, so their changelogs apply to this upgrade as well.

## 0.4.0-alpha

- **Breaking for persistence providers.** Implement `InternerSnapshot IInternerWriteSession.LoadAll()` on the connection holding the write lock. Before minting a new id the interner checks whether another deployment has already stored the same type under another spelling, and links the current spelling to its original id. Upgrade every writer before overlapping deployments that use different spellings.
- If spellings of one stored id resolve to different types, loading stops and reports the id, spellings and types. An unresolved stored identity with the same current name also prevents minting.
- Type-filtered reads now find rows another deployment wrote under a different spelling after this deployment started. A missing current spelling triggers a read of all stored ids and spellings.
- Loading a stored type spelling now propagates type-map and assembly-load failures before a new database id can be minted. After the failure is repaired, the type keeps its original id and data stored under it remains readable.
- **Requires newer minor versions of other Compze packages:** Compze.TypeIdentifiers 0.6.0-alpha (was 0.5.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.3.0-alpha

- **Breaking for interner implementations:** implement `ITypeIdInterner.TryGetTypeId(internedId, out typeId)`. It returns false for an unknown ID or a stored spelling this deployment cannot resolve.
- **Requires newer minor versions of other Compze packages:** Compze.TypeIdentifiers 0.5.0-alpha (was 0.3.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.2.0-alpha

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.
- **Requires newer minor versions of other Compze packages:** Compze.TypeIdentifiers 0.3.0-alpha (was 0.2.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.1.1-alpha

- Members that only the interner's own machinery reads leave the public surface: `TypeIdInterner`'s constructor (it is resolved, never constructed by hand) and `InternerSnapshot`'s `Types` and `Spellings` projections.
- The visibility sweep reaches this package: non-public machinery moves below `_internal`/`_private` namespace sections — the markers that replaced the old `Internal`/`Private` spelling — and types and members are narrowed to the least visibility that compiles.

## 0.1.0-alpha

- Initial pre-release
