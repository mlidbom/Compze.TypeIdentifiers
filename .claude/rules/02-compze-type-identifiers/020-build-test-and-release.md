# Building, testing and releasing

## Build and test through the C-* commands

Every build and test run goes through the development commands in `DevScripts/`. Load your checkout's own, in
PowerShell 7 at its root, and run them in the same session:

```powershell
. ./load-development-commands.ps1
C-Build                     # zero warnings: read the count in its last line, which covers every project
C-Test -NoBuild             # every specification; -Filter, -Iterations and the rest: Get-Help C-Test -Full
```

`C-Get-Commands` lists them. In Bash: `pwsh -NoProfile -Command '. ./load-development-commands.ps1; C-Test'`, whose exit
code is 1 when the command failed.

## CI

`.github/workflows/ci.yml` runs C-Build and C-Test on pushes to main and pull requests: on Linux in Release, with SQL Server,
MySQL and PostgreSQL in service containers, and on Windows in Debug, with PostgreSQL and SQL Server LocalDB, which GitHub's
image has installed, and no MySQL. Each job writes the combinations of the servers it has into `TestUsingDatabasesAndContainers`,
and starts a DbPool service that owns them with `.github/scripts/start-dbpool-service.sh`: the tool Compze.DbPool.Service, at the
version `.config/dotnet-tools.json` pins. dbpool-head tells ti-head of each release that changes the service, to raise the pin.

A push to another branch starts none: `gh workflow run ci.yml --ref <branch>` does. A push to main that changes only
`.aigents/` starts none either.

## The interning specifications' databases

`test/Compze.TypeIdentifiers.Interning.Specifications` runs each `[EachDatabaseTheory]` once for each line of
`TestUsingDatabasesAndContainers` beside its project file: a database, `MsSql`, `MySql` or `PgSql`, and a container,
`Microsoft` or `Autofac`. Git ignores the file, so that each checkout chooses its own. The first build makes it from
`TestUsingDatabasesAndContainers.example`, which lists all six combinations. A build copies it to the output folder,
where it is read, so rebuild after changing it.

The databases come from a DbPool service, through Compze.DbPool's packages. Magnus's machines each run one at
127.0.0.1:7531, over their own three servers, which a build that sets no `CompzeDbPoolService` uses. To use threadripper's,
build with `-p:CompzeDbPoolService=192.168.0.11:7531`.

## Releasing

A release publishes each package whose version, the `<Version>` in its project file, no release has published yet:
each whose tag, `<package>/v<version>`, GitHub doesn't have. `ti-head` decides each release, and tells Compze's and the
consumers' heads before it and once the shared feed serves it.

1. **Prepare on the work branch,** after its last merge of main: `C-Prepare-Release -Package <package>` raises the
   package's version, minor by default, `-Patch` for fixes alone, and gives its CHANGELOG.md a heading `## <version>`.
   It does the same for each package that uses its internals, and for those that use theirs:
   - Compze.TypeIdentifiers.Interning with Compze.TypeIdentifiers;
   - the three Sql copies and the three backends with Compze.TypeIdentifiers.Sql.Common;
   - each backend with its server's Sql copy, such as Compze.TypeIdentifiers.Interning.MySql with
     Compze.TypeIdentifiers.Sql.MySql.

   A change to the analyzer or the code fix is a change to Compze.TypeIdentifiers' package, which carries them. Under each
   heading, write what changed for a consumer of that package. Commit.
2. **Check it as publishing will:** `C-SimulateRelease` packs every package and runs
   `.github/scripts/check_the_release.py` on them. It shows which packages the release publishes, and their notes.
3. **Verify:** push the branch, then `C-Verify-ReleaseCommit`, which runs CI on the pushed commit and requires it to pass
   with no warnings.
4. **The go:** send `ti-head` the SHA, each package and version, and the evidence. On its go, ti-head fast-forwards main to
   the SHA and pushes it, and the release runs with `C-Release -Commit <SHA>`. It runs `.github/workflows/publish.yml` on
   main, which requires main at the SHA and a passed CI run of it, packs and checks the release, and publishes it to the
   shared feed with this repository's deploy key, the Actions secret `NUGET_FEED_DEPLOY_KEY`. Once the shared feed serves
   the release, it creates each package's GitHub release and tag.
5. **Follow it:** `C-Release` returns once the shared feed serves the release; then tell `ti-head`. When following
   is interrupted, `C-Wait-ForReleaseToFinishPublishing` takes it up again. Nothing waits for nuget.org: it has locked
   Magnus's account since 2026-12-10, so the `nuget-org` job is paused (Magnus, 2026-12-19), and a run doesn't try it.

`C-Pack` packs every package at a trial version, for a consumer to try a build before its release.
