# Compze.TypeIdentifiers

Give .NET types stable identifiers that survive renames and moves. Each assembly maps its types to GUIDs.
Arrays and constructed generic types get identifiers composed from the identifiers of their parts.

## What is Compze?

Compze is a .NET framework for building expressive domains through **Teventive programming** and **Typermedia APIs**. [Learn more](https://compze.net/)

## Installation

```shell
dotnet add package Compze.TypeIdentifiers
```

## Check for missing type ids at build time

In an assembly of values, set `AssemblyTypeMapperAttribute.IsExhaustive` on the assembly's mapper.

```csharp
using Compze.TypeIdentifiers;

[assembly: AssemblyTypeMapper(typeof(Orders.TypeIds), IsExhaustive = true)]
```

The analyzer warns about every unmapped type in the assembly that can be a value, including interfaces
and abstract types. The code fix adds a mapping with a new GUID. Leave the argument out in assemblies
that also contain services. The check is off by default and has no effect at run time.

## What a type map lists

`ITypeMap.Assemblies` gives you the set of assemblies the map was built from, including Compze.SystemBX.
It includes assemblies declared stable-named and assemblies whose mapper maps no types.
Framework assemblies are excluded. Their types are already stable-named, so
`TypeMapBuilder.UseStableNameStrategyForAssemblyContaining<T>()` rejects a framework type as `T`.

- `ITypeMap.MappedTypes` lists the types mapped to GUIDs with `IAssemblyTypeMappingRegistrar.Map<T>`.
- `ITypeMap.MappedOpenGenericTypes` lists the generic type definitions mapped with
  `IAssemblyTypeMappingRegistrar.MapOpenGeneric`. The map composes ids for constructed types on demand.
- `ITypeMap.StableNamedAssemblyTypes` lists all types of assemblies explicitly declared stable-named.
- `ITypeMap.IsStableNamed(type)` also returns true for framework types, which are absent from the listings.

## License

Apache-2.0
