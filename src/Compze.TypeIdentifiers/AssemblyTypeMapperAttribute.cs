namespace Compze.TypeIdentifiers;

/// <summary>
/// Assembly-level attribute that points to a class implementing <see cref="IAssemblyTypeMapper"/>.
/// Each assembly that has mapped types should declare exactly one of these.
/// </summary>
[AttributeUsage(AttributeTargets.Assembly)]
public sealed class AssemblyTypeMapperAttribute(Type mapper) : Attribute
{
   /// <summary>The type that implements <see cref="IAssemblyTypeMapper"/>.</summary>
#pragma warning disable CA1019 // Mapper is intentionally internal: consumed only by the framework's assembly scanning, not part of the public API surface.
   internal Type Mapper { get; } = mapper;
#pragma warning restore CA1019

   /// <summary>
   /// Set to <see langword="true"/> when the mapper must map every type in the assembly that can be a value,<br/>
   /// including interfaces and abstract types. The analyzer warns about each missing mapping and the code fix<br/>
   /// assigns a new GUID. Use this for an assembly of values, such as a tapi. Leave it off for assemblies<br/>
   /// that also contain services, which need no type id.
   /// </summary>
   /// <remarks>
   /// Compze writes a value with the type id of its type wherever the type it is declared as isn't the type it is: a value held<br/>
   /// behind an interface or an abstract type, or an array or a list held behind one of .NET's collection interfaces, which is<br/>
   /// written with the type id of its items' type. A type with no type id fails only then, when such a value is first written.<br/>
   /// So every type a value can be needs one, interfaces and abstract types too: what can never be a value needs none, such as<br/>
   /// a static class, a delegate, an attribute, a JSON converter or the mapper itself.
   /// </remarks>
   /// <remarks>
   /// Read only by the analyzer, when it compiles the assembly: nothing at run time reads it, so it costs nothing when the<br/>
   /// <see cref="ITypeMap"/> is built.
   /// </remarks>
   public bool IsExhaustive { get; set; }
}
