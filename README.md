# Compze.TypeIdentifiers

Stable type identity for .NET, from the [Compze](https://github.com/mlidbom/Compze) family: types mapped to GUIDs that
survive renames and moves, and interned per database as small integers.

| Package | What it is |
|---|---|
| Compze.TypeIdentifiers | The type map and type ids, with the analyzer of a type that has no type id and its code fix. |
| Compze.TypeIdentifiers.DependencyInjection | One type map composed from what each component of a Compze.DependencyInjection container requires. |
| Compze.TypeIdentifiers.Interning | A type id interned per database as a small integer. Uses Compze.TypeIdentifiers' internals and requires the exact version it was built against. |
| Compze.TypeIdentifiers.Interning.MicrosoftSql | The interner's tables in SQL Server. |
| Compze.TypeIdentifiers.Interning.MySql | The interner's tables in MySQL. |
| Compze.TypeIdentifiers.Interning.PostgreSql | The interner's tables in PostgreSQL. |
| Compze.TypeIdentifiers.Sql.Common, .MicrosoftSql, .MySql and .PostgreSql | For the interner's own use only: the SQL its backends run on. Don't take a dependency on these. |

Each package's own README.md, in `src/<package>`, says how to use it, and its CHANGELOG.md what changed in each version.

## Releases

Each package has its own version, in its project file, and each release of it its own tag, `<package>/v<version>`, such
as `Compze.TypeIdentifiers/v0.70.0-alpha`. Each release of a package releases the packages that use its internals too,
since they require the exact version they were built against. Their releases up to 0.70.0-alpha, in December 2026, were
made from Compze.

## Building

The development commands, the C-* commands, build and test the repository. In PowerShell 7, at the root of a checkout:

```powershell
. ./load-development-commands.ps1   # imports this checkout's C-* commands
C-Build                             # builds, and counts the warnings in every project
C-Test                              # builds, runs every specification, and names each that failed
C-Get-Commands                      # lists the commands; Get-Help <command> -Full says all of each
```

They are in `DevScripts/`. The .NET SDK that `global.json` names is required.

The interning specifications run on SQL Server, MySQL and PostgreSQL databases that a
[DbPool](https://github.com/mlidbom/Compze.DbPool) service lends, at 127.0.0.1:7531 unless the build sets
`CompzeDbPoolService`. Which servers and containers they run on, `test/Compze.TypeIdentifiers.Interning.Specifications/TestUsingDatabasesAndContainers`
says, which the first build makes from the example beside it.

## License

Apache-2.0: see LICENSE.txt.
