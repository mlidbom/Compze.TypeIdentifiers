# Compze.TypeIdentifiers

Give .NET types stable identifiers that survive renames and moves. Each assembly maps its types to GUIDs.
Arrays and constructed generic types get identifiers composed from the identifiers of their parts.

## What is Compze?

Compze is a .NET framework for building expressive domains through **Teventive programming** and **Typermedia APIs**. [Learn more](https://compze.net/)

## Installation

```shell
dotnet add package Compze.TypeIdentifiers
```

## What a type map lists

`ITypeMap.Assemblies` gives you the set of assemblies the map was built from, including Compze.SystemBX.
It includes assemblies declared stable-named and assemblies whose mapper maps no types.
Framework assemblies appear only when explicitly declared.

- `ITypeMap.MappedTypes` lists the types mapped to GUIDs with `IAssemblyTypeMappingRegistrar.Map<T>`.
- `ITypeMap.MappedOpenGenericTypes` lists the generic type definitions mapped with
  `IAssemblyTypeMappingRegistrar.MapOpenGeneric`. The map composes ids for constructed types on demand.
- `ITypeMap.StableNamedAssemblyTypes` lists all types of assemblies explicitly declared stable-named.
- `ITypeMap.IsStableNamed(type)` also returns true for framework types, even when their assemblies were never declared.

## License

Apache-2.0
