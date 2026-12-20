using Compze.DependencyInjection.Abstractions;
using Compze.Must;
using Compze.SystemBX.CollectionsBX.GenericBX;
using Compze.Tests.Infrastructure.ConsumerProjects;
using Compze.TypeIdentifiers.Specifications.TestInfrastructure;
using Compze.xUnitBDD;

namespace Compze.TypeIdentifiers.Specifications;

/// <summary>
/// The assemblies a map was built from and the types a serializer can discover through <see cref="ITypeMap.MappedTypes"/>,<br/>
/// <see cref="ITypeMap.StableNamedAssemblyTypes"/> and <see cref="ITypeMap.MappedOpenGenericTypes"/>,<br/>
/// and which types satisfy <see cref="ITypeMap.IsStableNamed"/>.
/// </summary>
/// <remarks>The assembly of <see cref="ContainerOptions"/> declares no mappings of its own, so it is the one declared stable-named.</remarks>
public class What_a_type_map_lists
{
   readonly ITypeMap _map = new TypeMapBuilder().MapTypesFromAssembly(typeof(RegistrationTestEntity).Assembly)
                                                .UseStableNameStrategyForAssemblyContaining<ContainerOptions>()
                                                .Build();

   [XF] public void assemblies_include_the_mapped_assembly() =>
      _map.Assemblies.Must().Contain(typeof(RegistrationTestEntity).Assembly);

   [XF] public void assemblies_include_the_stable_named_assembly() =>
      _map.Assemblies.Must().Contain(typeof(ContainerOptions).Assembly);

   [XF] public void with_no_declarations_the_only_assembly_is_Compze_SystemBX() =>
      new TypeMapBuilder().Build().Assemblies.SetEquals([typeof(ImmutableValueEqualityList<>).Assembly]).Must().BeTrue();

   [XF] public void assemblies_exclude_framework_assemblies_by_default() =>
      _map.Assemblies.Contains(typeof(string).Assembly).Must().BeFalse();

   [XF] public void assemblies_include_an_explicitly_declared_framework_assembly() =>
      new TypeMapBuilder().UseStableNameStrategyForAssemblyContaining<string>().Build().Assemblies.Must().Contain(typeof(string).Assembly);

   [XF] public async Task declaring_an_assembly_that_maps_no_types_adds_it_only_to_subsequent_maps()
   {
      var assembly = await ConsumerProject.With(TypeMappers.WithTheMapMethodsBody("{}"), types: "").Loaded();
      var builder = new TypeMapBuilder();
      var before = builder.Build();
      var after = builder.MapTypesFromAssembly(assembly).Build();

      after.Assemblies.Must().Contain(assembly);
      before.Assemblies.Contains(assembly).Must().BeFalse();
   }

   [XF] public void mapped_types_include_a_type_mapped_by_its_assembly() =>
      _map.MappedTypes.Must().Contain(typeof(RegistrationTestEntity));

   [XF] public void mapped_types_exclude_types_constructed_from_a_mapped_generic_definition() =>
      _map.MappedTypes.Contains(typeof(RegistrationTestGeneric<RegistrationTestEntity>)).Must().BeFalse();

   [XF] public void mapped_open_generic_types_include_the_mapped_generic_definition() =>
      _map.MappedOpenGenericTypes.Must().Contain(typeof(RegistrationTestGeneric<>));

   [XF] public void stable_named_assembly_types_include_a_type_of_the_declared_assembly() =>
      _map.StableNamedAssemblyTypes.Must().Contain(typeof(ContainerOptions));

   [XF] public void stable_named_assembly_types_exclude_framework_types_by_default() =>
      _map.StableNamedAssemblyTypes.Contains(typeof(string)).Must().BeFalse();

   [XF] public void a_framework_type_is_stable_named() => _map.IsStableNamed(typeof(string)).Must().BeTrue();

   [XF] public void a_type_of_a_stable_named_assembly_is_stable_named() => _map.IsStableNamed(typeof(ContainerOptions)).Must().BeTrue();

   [XF] public void a_type_mapped_to_a_guid_is_not_stable_named() => _map.IsStableNamed(typeof(RegistrationTestEntity)).Must().BeFalse();
}
