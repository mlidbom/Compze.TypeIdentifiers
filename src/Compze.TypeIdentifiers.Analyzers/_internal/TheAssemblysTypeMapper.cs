using Compze.TypeIdentifiers.Analyzers._private;
using Microsoft.CodeAnalysis;

namespace Compze.TypeIdentifiers.Analyzers._internal;

/// <summary>
/// The type mapper declared with <c>[assembly: AssemblyTypeMapper(typeof(TheMapper), IsExhaustive = true)]</c>.<br/>
/// Its <c>IAssemblyTypeMapper.Map</c> method must map every type of the assembly that can be a value.
/// </summary>
sealed class TheAssemblysTypeMapper
{
   /// <summary>The mapper: the class the attribute names, which implements <c>IAssemblyTypeMapper</c>.</summary>
   internal INamedTypeSymbol Mapper { get; }

   /// <summary>The attribute that declares the mapper, which a warning that the mapper can't be read at all is reported at.</summary>
   internal AttributeData Declaration { get; }

   /// <summary>Compze.TypeIdentifiers' types as the compilation sees them, which the mapper is declared and written with.</summary>
   internal CompzeTypeIdentifiersTypes Types { get; }

   /// <summary>
   /// Whether the mapper is declared in the assembly whose types it maps, as it must be for its <c>Map</c> method to be read: one in<br/>
   /// another assembly, which the attribute may name, is no code of this compilation's.
   /// </summary>
   internal bool IsDeclaredInTheAssembly { get; }

   TheAssemblysTypeMapper(INamedTypeSymbol mapper, AttributeData declaration, CompzeTypeIdentifiersTypes types, IAssemblySymbol assembly)
   {
      Mapper = mapper;
      Declaration = declaration;
      Types = types;
      IsDeclaredInTheAssembly = SymbolEqualityComparer.Default.Equals(mapper.ContainingAssembly, assembly);
   }

   /// <summary>
   /// Returns the mapper that <paramref name="compilation"/>'s assembly declares exhaustive,<br/>
   /// or <see langword="null"/> if the assembly declares no such mapper.
   /// </summary>
   internal static TheAssemblysTypeMapper? FindExhaustiveMapper(Compilation compilation)
   {
      if(CompzeTypeIdentifiersTypes.Of(compilation) is not {} types) return null;
      var declaration = compilation.Assembly.GetAttributes()
                                   .FirstOrDefault(it => SymbolEqualityComparer.Default.Equals(it.AttributeClass, types.AssemblyTypeMapperAttribute));
      return declaration?.ConstructorArguments.FirstOrDefault().Value is INamedTypeSymbol mapper && IsExhaustive(declaration)
                ? new TheAssemblysTypeMapper(mapper, declaration, types, compilation.Assembly)
                : null;
   }

   /// <summary>
   /// Whether <paramref name="type"/> is the type the mapper gives a type id with <c>Map&lt;T&gt;</c>, or, for a generic type, or one<br/>
   /// nested in a generic type, with <c>MapOpenGeneric</c>, given <c>typeof</c> of the type with its type arguments left out:<br/>
   /// <c>typeof(TheType&lt;&gt;)</c>.
   /// </summary>
   internal static bool IsMappedWithMapOpenGeneric(INamedTypeSymbol type) => type.IsGenericType;

   static bool IsExhaustive(AttributeData declaration) =>
      declaration.NamedArguments.Any(it => it is { Key: "IsExhaustive", Value.Value: true });
}
