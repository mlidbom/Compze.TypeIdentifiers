using Compze.DependencyInjection.Abstractions;
using Compze.Must;
using Compze.xUnitBDD;

namespace Compze.TypeIdentifiers.Specifications;

public class The_GUID_of_a_type_id
{
   readonly ITypeMap _map = new TypeMapBuilder().MapTypesFromAssemblyContaining<RegistrationTestEntity>()
                                                .UseStableNameStrategyForAssemblyContaining<ContainerOptions>()
                                                .Build();

   [XF] public void is_the_assigned_GUID_when_looking_up_a_mapped_type() =>
      _map.GetId(typeof(RegistrationTestEntity)).Guid.Must().Be(Guid.Parse(EndToEndTestMappings.RegistrationTestEntityId));

   [XF] public void is_the_assigned_GUID_when_reading_the_persisted_string_of_a_mapped_type() =>
      _map.GetId($"{EndToEndTestMappings.RegistrationTestEntityId}, 0").Guid.Must().Be(Guid.Parse(EndToEndTestMappings.RegistrationTestEntityId));

   [XF] public void is_null_for_a_framework_type() => _map.GetId(typeof(string)).Guid.Must().BeNull();

   [XF] public void is_null_for_a_type_of_an_assembly_declared_stable_named() => _map.GetId(typeof(ContainerOptions)).Guid.Must().BeNull();

   [XF] public void is_null_for_an_array_of_a_mapped_type() => _map.GetId(typeof(RegistrationTestEntity[])).Guid.Must().BeNull();

   [XF] public void is_null_for_a_type_constructed_from_a_mapped_generic_type_definition() =>
      _map.GetId(typeof(RegistrationTestGeneric<RegistrationTestEntity>)).Guid.Must().BeNull();

   [XF] public void is_null_for_a_type_constructed_from_a_framework_generic_type_definition() =>
      _map.GetId(typeof(List<RegistrationTestEntity>)).Guid.Must().BeNull();
}
