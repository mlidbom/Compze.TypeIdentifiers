# Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql

SQL Server backend for [Compze.Internals.TypeIdentifiers.Interning](https://www.nuget.org/packages/Compze.Internals.TypeIdentifiers.Interning): keeps the database-local `TypeId` → `int` mapping in a container's Compze SQL Server domain database, which [Compze.Sql.MicrosoftSql](https://www.nuget.org/packages/Compze.Sql.MicrosoftSql) declares.

```csharp
registrar.MsSqlDomainDatabase("Accounts")
         .MsSqlTypeIdInterner();
```

The interner's tables are created with the database's schema. It reads and writes them on connections of its own, outside any transaction, and serializes its writes across processes with a lock of the database server's. The container also needs an `ITypeMap` and a `TimeProvider`.

## What is Compze?

Compze is a .NET framework for building expressive domains through **Teventive programming** and **Typermedia APIs**. [Learn more](https://compze.net/)

## Installation

```shell
dotnet add package Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql
```

## License

Apache-2.0
