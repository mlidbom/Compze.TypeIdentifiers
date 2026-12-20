using Compze.Tests.Infrastructure.ConsumerProjects;

namespace Compze.TypeIdentifiers.Specifications.TestInfrastructure;

/// <summary>The files of type mappers that a consumer writes, for <see cref="ConsumerProject"/>, each in the namespace <c>Consumer</c>.</summary>
static class TypeMappers
{
   /// <summary>
   /// Declares <c>Consumer.TypeIds</c> exhaustive and chains the mapping <paramref name="calls"/>,<br/>
   /// such as <c>.Map&lt;Registered&gt;("…")</c>, each on its own line.
   /// </summary>
   internal static string CreateExhaustiveMapper(params string[] calls) =>
      $$"""
        using Compze.TypeIdentifiers;

        [assembly: AssemblyTypeMapper(typeof(Consumer.TypeIds), IsExhaustive = true)]

        namespace Consumer;

        class TypeIds : IAssemblyTypeMapper
        {
           public void Map(IAssemblyTypeMappingRegistrar map) => map
              {{string.Join("\n      ", calls)}};
        }
        """;

   /// <summary>
   /// Gives <c>Consumer.TypeIds.Map</c> the parameter <c>map</c> and the block or expression body <paramref name="mapMethodsBody"/>.<br/>
   /// Pass an empty string for <paramref name="isExhaustiveArgument"/> to omit <c>AssemblyTypeMapperAttribute.IsExhaustive</c>.
   /// </summary>
   internal static string WithTheMapMethodsBody(string mapMethodsBody, string isExhaustiveArgument = ", IsExhaustive = true") =>
      $$"""
        using Compze.TypeIdentifiers;

        [assembly: AssemblyTypeMapper(typeof(Consumer.TypeIds){{isExhaustiveArgument}})]

        namespace Consumer;

        class TypeIds : IAssemblyTypeMapper
        {
           public void Map(IAssemblyTypeMappingRegistrar map) {{mapMethodsBody}}
        }
        """;
}
