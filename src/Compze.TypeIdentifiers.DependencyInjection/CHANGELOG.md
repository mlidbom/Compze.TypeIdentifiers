# Changelog

All notable changes to Compze.TypeIdentifiers.DependencyInjection will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/).

## 0.71.0-alpha

No code changes. What changed is what the package requires:

- **Requires Compze.DependencyInjection 0.75.0-alpha (was 0.69.1-alpha).** Upgrade the container package you use,
  Compze.DependencyInjection.Microsoft or Compze.DependencyInjection.Autofac, to that version too. If your code uses
  Compze.DependencyInjection itself, this upgrade raises it past the breaking changes of 0.70.0-alpha to 0.75.0-alpha:
  [its changelog](https://github.com/mlidbom/Compze.DependencyInjection/blob/main/src/Compze.DependencyInjection/CHANGELOG.md) says
  what to change.
- **The package no longer brings in Compze.Contracts,** which came with Compze.DependencyInjection and Compze.TypeIdentifiers.
  If your code uses Compze.Contracts and got it only through this
  package, reference Compze.Contracts 0.8.0 yourself, or move your code to Compze.Internals.Contracts, whose
  [changelog](https://github.com/mlidbom/Compze.Utilities/blob/main/src/Compze.Internals.Contracts/CHANGELOG.md) says how. The
  two work side by side.
- **Requires Compze.TypeIdentifiers 0.74.0-alpha (was 0.70.1-alpha).** Its
  [changelog](https://github.com/mlidbom/Compze.TypeIdentifiers/blob/main/src/Compze.TypeIdentifiers/CHANGELOG.md) from
  0.71.0-alpha on applies.

## 0.70.1-alpha

- **No code changes: the first release from the type identifiers' own repository,**
  [mlidbom/Compze.TypeIdentifiers](https://github.com/mlidbom/Compze.TypeIdentifiers). The package's links and
  its source link point there; those of 0.70.0-alpha point to Compze's repository.
- **Requires Compze.TypeIdentifiers at a minimum version, 0.70.1-alpha, no longer at exactly the version it was built
  with.** It uses none of its internals, so a newer one serves it too.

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

## 0.2.1-alpha

- **Its README says *tapi* where it said "contracts assembly":** the assembly of the tessages a domain converses through. Nothing else changed.
- **Requires newer minor versions of other Compze packages:** Compze.DependencyInjection 0.21.0-alpha (was 0.9.0-alpha), Compze.TypeIdentifiers 0.12.1-alpha (was 0.3.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.2.0-alpha

- **Targets .NET 11 (`net11.0`) instead of .NET 10, and is compiled with runtime async:** the runtime, instead of state machines the compiler generates, suspends and resumes its async methods, so live stack traces show the real call chain. An application that uses this version must target .NET 11.
- **Requires newer minor versions of other Compze packages:** Compze.DependencyInjection 0.9.0-alpha (was 0.8.0-alpha), Compze.TypeIdentifiers 0.3.0-alpha (was 0.2.0-alpha). Upgrading to this version upgrades each package listed here too, so their changelogs apply to this upgrade as well.

## 0.1.0-alpha

- Initial pre-release. The package exists because composing a type map is a container concern and identifying types is not: `Compze.TypeIdentifiers` stays dependency-free, and the composition moves here.
- `RequireMappedTypesFromAssemblyContaining<T>()` and `RequireStableTypeNamesFromAssemblyContaining<T>()` on `IComponentRegistrar`: a component declares the assemblies whose type identity it depends on, the way it declares any other dependency. Declaring the same assembly from several components costs nothing; declaring it two different ways — mapped by one, stable-named by another — throws when the map is built, because the two disagree about what that assembly's persisted type identity is.
- `RegisterTypeMap()` installs the container's one `ITypeMap` on whichever requirement is declared first. What is registered is a recipe, not a map: it reads the whole finished requirement set when the container builds, so every declaration is included no matter what order they arrived in. A container that already carries an `ITypeMap` keeps it.
