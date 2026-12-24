using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace Compze.TypeIdentifiers;

/// <summary>
/// Converts between .NET <see cref="Type"/> objects and their canonical <see cref="TypeId"/> identities,
/// and resolves persisted <c>$type</c> strings back to identities. The sole factory for <see cref="TypeId"/>.
/// </summary>
/// <remarks>
/// A map built from an assembly loaded into an <see cref="System.Runtime.Loader.AssemblyLoadContext"/> of its own, such as a plugin's, gives its<br/>
/// types, and arrays and constructed generic types of them, the ids the same types have in the default context, whichever contextual reflection<br/>
/// context is current. A <c>$type</c> string that names a type, rather than giving its GUID, is resolved in the current contextual reflection<br/>
/// context: see <see cref="System.Runtime.Loader.AssemblyLoadContext.EnterContextualReflection()"/>.
/// </remarks>
public interface ITypeMap
{
   /// <summary>Returns the canonical <see cref="TypeId"/> for any type — leaf, constructed, or stable.</summary>
   TypeId GetId(Type type);

   /// <summary>
   /// Resolves a persisted canonical <c>$type</c> string to its canonical <see cref="TypeId"/>. Read
   /// <see cref="TypeId.Type"/> for the resolved .NET type and <see cref="TypeId.CanonicalString"/> for the
   /// persisted form. Throws if the string resolves to a type that is neither mapped nor registered stable.
   /// </summary>
   TypeId GetId(string persistedTypeString);

   /// <summary>
   /// Returns the canonical <see cref="TypeId"/> for <paramref name="type"/>, or <c>false</c> if it is neither
   /// mapped nor resolvable as a stable type — i.e. when <see cref="GetId(Type)"/> would throw.
   /// </summary>
   bool TryGetId(Type type, [NotNullWhen(true)] out TypeId? id);

   /// <summary>
   /// Resolves <paramref name="persistedTypeString"/> as <see cref="GetId(string)"/> does, or returns <c>false</c> where that
   /// would throw because the string names a type this map can't resolve: a GUID it has no mapping for, or a type that
   /// isn't loaded, or is neither mapped nor from a stable assembly. A string that isn't a canonical <c>$type</c> string at
   /// all still throws a <see cref="FormatException"/>: <c>false</c> would tell a caller that reads stored data that the type
   /// is gone, where the data is corrupt.
   /// </summary>
   bool TryGetId(string persistedTypeString, [NotNullWhen(true)] out TypeId? id);

   /// <summary>Throws if any of the given types lack a mapping.</summary>
   void AssertMappingsExistFor(IEnumerable<Type> types);

   ///<summary>The assemblies this map was built from. This includes every assembly given to<br/>
   /// <see cref="TypeMapBuilder.MapTypesFromAssembly"/>, <see cref="TypeMapBuilder.MapTypesFromAssemblyContaining{T}"/> or<br/>
   /// <see cref="TypeMapBuilder.UseStableNameStrategyForAssemblyContaining{T}"/>, even if its mapper maps no types.<br/>
   /// Every map includes <c>Compze.SystemBX</c> and excludes framework assemblies.</summary>
   IReadOnlySet<Assembly> Assemblies { get; }

   ///<summary>The types mapped to GUIDs with <see cref="IAssemblyTypeMappingRegistrar.Map{T}"/>.<br/>
   /// A serializer that needs to know possible value types in advance, such as one using <c>System.Text.Json</c><br/>
   /// polymorphism, can read this listing together with <see cref="StableNamedAssemblyTypes"/>.</summary>
   ///<remarks>The map composes ids for arrays and constructed generic types from their parts on demand.<br/>
   /// It doesn't list those combinations. See <see cref="MappedOpenGenericTypes"/> for the generic type definitions.</remarks>
   IReadOnlyCollection<Type> MappedTypes { get; }

   ///<summary>All types of the assemblies declared stable-named with<br/>
   /// <see cref="TypeMapBuilder.UseStableNameStrategyForAssemblyContaining{T}"/>. Their ids are their .NET names.<br/>
   /// Framework types satisfy <see cref="IsStableNamed"/> but are excluded from this listing.</summary>
   IReadOnlyCollection<Type> StableNamedAssemblyTypes { get; }

   ///<summary>The generic type definitions mapped to GUIDs with <see cref="IAssemblyTypeMappingRegistrar.MapOpenGeneric"/>.<br/>
   /// The map can't list every type constructed from a definition in advance. It composes each id from the definition's GUID<br/>
   /// and the ids of the type arguments.</summary>
   IReadOnlyCollection<Type> MappedOpenGenericTypes { get; }

   ///<summary>Whether the map uses the .NET name of <paramref name="type"/> for its identity.<br/>
   /// This holds for framework types and for types of assemblies declared stable-named.</summary>
   bool IsStableNamed(Type type);
}
