# Compze.TypeIdentifiers.DependencyInjection

Each component declares which assemblies' types it needs. The container combines those declarations into one immutable
`TypeIdentifiers.ITypeMap`. With Compze.TypeIdentifiers 0.72.0-alpha or later, `ITypeMap.Assemblies` lists all the
assemblies the components declared, plus Compze.SystemBX.
Framework types are already stable-named. Declaring their assemblies makes composition fail.

## What is Compze?

Compze is a .NET framework for building expressive domains through **Teventive programming** and **Typermedia APIs**. [Learn more](https://compze.net/)

## What's in this package?

- **`TypeMappingRegistrar.RequireMappedTypesFromAssemblyContaining<T>()`** declares that the component needs the GUID mappings from the assembly containing `T`.
- **`TypeMappingRegistrar.RequireStableTypeNamesFromAssemblyContaining<T>()`** declares that the map should use the .NET names of that assembly's types as their ids.
- **`TypeMappingRegistrar.RegisterTypeMap()`** registers the container's `TypeIdentifiers.ITypeMap`. The container composes it from all the declarations when first resolved, in any declaration order.

"Which assemblies must be mapped" is a dependency like any other, and belongs to the component that has it. Threading a mutable mapper through composition roots put the knowledge in the wrong place: every composition root had to know, and repeat, what its components needed.

Keeping composition in this package lets a domain's tapi identify its types without taking a dependency on a container.

## Installation

```shell
dotnet add package Compze.TypeIdentifiers.DependencyInjection
```

## Related packages

| Package | Description |
|---------|-------------|
| [Compze.TypeIdentifiers](https://www.nuget.org/packages/Compze.TypeIdentifiers/) | The type map these declarations compose |
| [Compze.DependencyInjection](https://www.nuget.org/packages/Compze.DependencyInjection/) | The container the declarations are made against |

## License

Apache-2.0
