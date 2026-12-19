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

## The interning specifications' databases

`test/Compze.TypeIdentifiers.Interning.Specifications` runs each `[EachDatabaseTheory]` once for each line of
`TestUsingDatabasesAndContainers` beside its project file: a database, `MsSql`, `MySql` or `PgSql`, and a container,
`Microsoft` or `Autofac`. Git ignores the file, so that each checkout chooses its own. The first build makes it from
`TestUsingDatabasesAndContainers.example`, which lists all six combinations. A build copies it to the output folder,
where it is read, so rebuild after changing it.

The databases come from a DbPool service, through Compze.DbPool's packages. Magnus's machines each run one at
127.0.0.1:7531, over their own three servers, which a build that sets no `CompzeDbPoolService` uses. To use threadripper's,
build with `-p:CompzeDbPoolService=192.168.0.11:7531`.
