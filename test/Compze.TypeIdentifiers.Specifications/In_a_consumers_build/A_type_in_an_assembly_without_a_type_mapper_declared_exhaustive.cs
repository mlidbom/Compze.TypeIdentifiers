using Compze.Must;
using Compze.Tests.Infrastructure.ConsumerProjects;
using Compze.TypeIdentifiers.Specifications.TestInfrastructure;
using Compze.xUnitBDD;

namespace Compze.TypeIdentifiers.Specifications.In_a_consumers_build;

public class A_type_in_an_assembly_without_a_type_mapper_declared_exhaustive
{
   [XF] public async Task that_is_unmapped_gets_no_warning_when_IsExhaustive_is_omitted() =>
      (await ConsumerProject.With(TypeMappers.WithTheMapMethodsBody("{ }", isExhaustiveArgument: ""),
                                  "namespace Consumer; public class Registered;")
                            .Warnings())
     .Must().BeEmpty();

   [XF] public async Task that_is_unmapped_gets_no_warning_when_IsExhaustive_is_false() =>
      (await ConsumerProject.With(TypeMappers.WithTheMapMethodsBody("{ }", isExhaustiveArgument: ", IsExhaustive = false"),
                                  "namespace Consumer; public class Registered;")
                            .Warnings())
     .Must().BeEmpty();

   [XF] public async Task gets_no_warning_where_the_assembly_declares_no_type_mapper() =>
      (await ConsumerProject.With("namespace Consumer; class NoMapper;", "namespace Consumer; public class Registered;")
                            .Warnings())
     .Must().BeEmpty();
}
