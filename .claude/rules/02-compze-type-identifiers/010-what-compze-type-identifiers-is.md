# What Compze.TypeIdentifiers is, and how this repository is laid out

Stable type identity for .NET, of the Compze family: types mapped to GUIDs that survive renames and moves, and interned
per database as small integers. It lived in Compze's repository and moved here with its history on 2026-12-19, at
0.70.0-alpha, so that it releases on its own cadence, verified by its own specifications. Compze consumes it as packages,
and Cloyt, Deskmancer and JAStudio through Compze.

> **Pre-1.0:** no compatibility constraints beyond what a release's changelog says. Optimize for the best long-term
> design. Code must still build with zero warnings, and every specification must still pass.

## Packages

Each package has its own version, in its project file, and its own cadence: a release publishes it when its version is
raised, under the tag `<package>/v<version>`.

- **Compze.TypeIdentifiers:** the type map, `ITypeMap`, and type ids. Its package carries in `analyzers/dotnet/cs` the
  analyzer of a type that can be a value and has no type id, Compze.TypeIdentifiers.Analyzers, and its code fix,
  Compze.TypeIdentifiers.CodeFixes, which are no packages of their own: a change to either is a change to
  Compze.TypeIdentifiers' package.
- **Compze.TypeIdentifiers.DependencyInjection:** composes one type map from what each component of a
  Compze.DependencyInjection container declares it requires.
- **Compze.Internals.TypeIdentifiers.Interning:** a type id interned per database as a small integer. It uses
  Compze.TypeIdentifiers' internals and requires the exact version it was built against, so each release of
  Compze.TypeIdentifiers releases it.
- **Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql**, **.MySql** and **.PostgreSql:** the interner on a container's
  Compze domain database, in each database server: its tables, created with the database's schema, and its own
  connections and write lock. They build on the public API of Compze.Internals.Sql.MicrosoftSql, .MySql and
  .PostgreSql, of mlidbom/Compze.Infrastructure, whose Compze.Sql.MicrosoftSql, .MySql and .PostgreSql declare the
  domain database. Compze.Internals.Sql knows nothing of the type identifiers: it deals in SQL alone (Magnus,
  2026-12-19).

The four interning packages are named Compze.Internals.* since 0.71.0-alpha, Compze.TypeIdentifiers.Interning* before:
they are for building Compze's components, such as its stores, which register the interner themselves. The core and
Compze.TypeIdentifiers.DependencyInjection keep their names, since applications use them directly, to give their types
their ids (Magnus, 2026-12-19, on topic
[TypeIdentifiers becomes Internals.TypeIdentifiers](cloyt:topic?id=a3422b06106248fba32a77b20346d69d)).

## Layout

- `src/<package>`: each package, with its README.md (the package's readme on nuget.org) and its CHANGELOG.md.
  `src/Compze.TypeIdentifiers/dev_docs` and `src/Compze.Internals.TypeIdentifiers.Interning/dev_docs` hold the design history.
- `test/Compze.TypeIdentifiers.Specifications`: the specifications of the public API, the analyzer's and the code fix's
  included, which compile consumer code through `test/Compze.Tests.Infrastructure.ConsumerProjects`.
- `test/Compze.TypeIdentifiers.InternalSpecifications`: the specifications of Compze.TypeIdentifiers' internals.
- `test/Compze.Internals.TypeIdentifiers.Interning.Specifications`: the interner's specifications, on each database server and
  container that `TestUsingDatabasesAndContainers` lists, with databases a DbPool service lends.
- `test/Compze.TypeIdentifiers.Tests.CodePolicies`: the code policies, which judge the compiled assemblies.
- `dev_docs/type-identifiers-coupling-inventory.md`: how the type identifiers moved out of Compze, and Magnus's
  decisions on it.
- No FlexRef: projects reference each other as projects, and the other Compze fprojs' packages as packages at the
  versions `Directory.Build.props` names: Compze.Contracts, Compze.Underscore and Compze.SystemBX of Compze.Utilities,
  Compze.Threading, Compze.DependencyInjection and Compze.Infrastructure's Compze.Internals.Sql line, in the
  libraries; Compze.Must, Compze.xUnitBDD, Compze.xUnitMatrix, Compze.Threading.Testing, Compze.DependencyInjection's
  containers, Compze.DbPool's, and Compze.Sql.MicrosoftSql, .MySql and .PostgreSql with their .Testing packages, in the
  specifications.

## Who owns it

`ti-head`, since 2026-12-19: the fproj, its main branch, and every release's go.
