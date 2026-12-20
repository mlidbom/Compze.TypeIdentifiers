using Compze.TypeIdentifiers._private;

namespace Compze.TypeIdentifiers;

/// <summary>
/// The canonical identity of a .NET type in a type-mapped system: the resolved <see cref="System.Type"/>
/// paired with its rename-safe canonical string representation.
/// <para>
/// A <see cref="TypeId"/> is always canonical for its type — two instances representing the same type are
/// equal and share the same <see cref="CanonicalString"/>. This invariant is guaranteed by construction:
/// instances can only be obtained from an <see cref="ITypeMap"/>, never built directly.
/// </para>
/// </summary>
public sealed class TypeId : IEquatable<TypeId>
{
   internal TypeId(Type type, TypeIdentifier identifier)
   {
      Type = type;
      Guid = identifier.Guid;
      CanonicalString = identifier.StringRepresentation;
   }

   /// <summary>The resolved .NET type.</summary>
   public Type Type { get; }

   /// <summary>
   /// The GUID assigned to <see cref="Type"/> by <see cref="IAssemblyTypeMappingRegistrar.Map{T}"/>.<br/>
   /// Returns <c>null</c> for framework and stable-named types and for ids composed from other ids,<br/>
   /// such as those of arrays and constructed generic types.
   /// </summary>
#pragma warning disable CA1720 // A GUID is the identity assigned to the type by IAssemblyTypeMappingRegistrar.Map<T>.
   public Guid? Guid { get; }
#pragma warning restore CA1720

   /// <summary>
   /// The canonical string used in serialized <c>$type</c> fields. Mapped components appear as
   /// <c>"GUID, 0"</c>; stable components keep their assembly-qualified names. Rename-safe.
   /// </summary>
   public string CanonicalString { get; }

   /// <summary>Returns the <see cref="CanonicalString"/>.</summary>
   public override string ToString() => CanonicalString;

   // Equality is type identity. .NET guarantees one Type instance per type per load context, so reference
   // equality on Type is both correct and cheaper than comparing canonical strings.
   /// <summary>Two <see cref="TypeId"/>s are equal when they identify the same .NET <see cref="Type"/>.</summary>
   public bool Equals(TypeId? other) => other is not null && Type == other.Type;
   /// <inheritdoc />
   public override bool Equals(object? obj) => Equals(obj as TypeId);
   /// <inheritdoc />
   public override int GetHashCode() => Type.GetHashCode();

   /// <summary>Determines whether two <see cref="TypeId"/>s identify the same .NET type.</summary>
   public static bool operator ==(TypeId? left, TypeId? right) => Equals(left, right);
   /// <summary>Determines whether two <see cref="TypeId"/>s identify different .NET types.</summary>
   public static bool operator !=(TypeId? left, TypeId? right) => !Equals(left, right);
}
