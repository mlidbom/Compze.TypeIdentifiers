using System.Diagnostics.CodeAnalysis;

namespace Compze.TypeIdentifiers._private;

/// <summary>A constructed generic type identified by its generic type definition's GUID and its type arguments' ids.</summary>
sealed class MappedGenericTypeIdentifier(Guid genericTypeDefinitionGuid, TypeIdentifier[] typeArguments) : TypeIdentifier
{
   public Guid GenericTypeDefinitionGuid { get; } = genericTypeDefinitionGuid;
   public TypeIdentifier[] TypeArguments { get; } = typeArguments;

   internal override string TypePart
   {
      get
      {
         var argsString = string.Join(",", TypeArguments.Select(arg => $"[{arg.StringRepresentation}]"));
         return $"{GenericTypeDefinitionGuid}[{argsString}]";
      }
   }

   internal override string AssemblyPart => "0";

   internal override IEnumerable<Guid> MappedLeafGuids => TypeArguments.SelectMany(it => it.MappedLeafGuids);

   internal override bool TryResolveToType(ITypeMappingLookup lookup, [NotNullWhen(true)] out Type? type)
   {
      type = lookup.TryGetOpenGenericType(GenericTypeDefinitionGuid, out var openGenericType) && TryResolveEach(TypeArguments, lookup, out var typeArguments)
                ? openGenericType.MakeGenericType(typeArguments)
                : null;
      return type != null;
   }
}
