using System.Reflection;

namespace Compze.TypeIdentifiers._private;

///<summary>The declarations a <see cref="TypeMap"/> answers from. These include every assembly the builder received,<br/>
/// even one whose mapper maps no types, because callers can ask for <see cref="ITypeMap.Assemblies"/>.</summary>
///<remarks>Two type maps of equal content answer every question alike in each contextual reflection context, so<br/>
/// <see cref="TypeMap.WithContent"/> hands out one map for equal content, and what is built for a map, such as a serializer's options, is<br/>
/// built once for every container that declares the same.</remarks>
///<remarks>Equality takes in every field, found by reflection rather than listed: a field added later is compared without anyone remembering<br/>
/// to. A content compared on less than all of it could hand a container a map that answers differently from what the container declared,<br/>
/// and its values would be written with the wrong type ids. A field whose type lacks value equality is compared by reference, which only<br/>
/// keeps maps from being shared.</remarks>
sealed class TypeMapContent : IEquatable<TypeMapContent>
{
   static readonly FieldInfo[] EveryField = typeof(TypeMapContent).GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

   internal TypeMapContent(IEnumerable<(Type Type, Guid Guid)> leafTypeMappings,
                           IEnumerable<(Guid RetiredGuid, Type ReadAs)> retiredGuids,
                           IEnumerable<(Type OpenGenericType, Guid Guid)> openGenericTypeMappings,
                           IEnumerable<Assembly> assemblies,
                           IEnumerable<Assembly> stableNamedAssemblies,
                           IEnumerable<string> stablePublicKeyTokens)
   {
      LeafTypeMappings = new SetWithValueEquality<(Type Type, Guid Guid)>(leafTypeMappings);
      RetiredGuids = new SetWithValueEquality<(Guid RetiredGuid, Type ReadAs)>(retiredGuids);
      OpenGenericTypeMappings = new SetWithValueEquality<(Type OpenGenericType, Guid Guid)>(openGenericTypeMappings);
      Assemblies = new SetWithValueEquality<Assembly>(assemblies);
      StableNamedAssemblies = new SetWithValueEquality<Assembly>(stableNamedAssemblies);
      StablePublicKeyTokens = new SetWithValueEquality<string>(stablePublicKeyTokens);
   }

   ///<summary>Each mapped leaf type and its GUID.</summary>
   internal SetWithValueEquality<(Type Type, Guid Guid)> LeafTypeMappings { get; }

   ///<summary>Each retired GUID, with the type a persisted type string holding it is read as.</summary>
   internal SetWithValueEquality<(Guid RetiredGuid, Type ReadAs)> RetiredGuids { get; }

   ///<summary>Each mapped generic type definition and its GUID.</summary>
   internal SetWithValueEquality<(Type OpenGenericType, Guid Guid)> OpenGenericTypeMappings { get; }

   internal SetWithValueEquality<Assembly> Assemblies { get; }

   ///<summary>The subset of <see cref="Assemblies"/> declared stable-named.</summary>
   internal SetWithValueEquality<Assembly> StableNamedAssemblies { get; }

   ///<summary>The public key tokens of the assemblies whose types keep their .NET names as their ids, such as .NET's own.</summary>
   internal SetWithValueEquality<string> StablePublicKeyTokens { get; }

   public bool Equals(TypeMapContent? other) => other is not null && EveryField.All(field => Equals(field.GetValue(this), field.GetValue(other)));
   public override bool Equals(object? obj) => Equals(obj as TypeMapContent);
   public override int GetHashCode() => EveryField.Aggregate(0, (hashCode, field) => HashCode.Combine(hashCode, field.GetValue(this)));
}
