using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.Internals.Sql.MicrosoftSql.Connections;
using Compze.Internals.Sql.MicrosoftSql.Schema;
using Compze.Internals.Sql.MicrosoftSql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql._private;
using Compze.TypeIdentifiers;

namespace Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql.Wiring;

///<summary>Registers the type-id interner on a container's SQL Server domain database: <see cref="MsSqlTypeIdInterner"/>.</summary>
public static class MsSqlTypeIdInternerRegistrar
{
   extension(IComponentRegistrar @this)
   {
      ///<summary>Registers the type-id interner, <see cref="ITypeIdInterner"/>, on the container's SQL Server domain database, unless an<br/>
      /// interner is registered already: it keeps its tables there, created with the database's schema, and reads and writes them on<br/>
      /// connections of its own. Called by each component that stores type ids, after the container has declared its domain database,<br/>
      /// such as with <c>MsSqlDomainDatabase(...)</c> of Compze.Sql.MicrosoftSql, and registered an <see cref="ITypeMap"/> and a <see cref="TimeProvider"/>.</summary>
      public IComponentRegistrar MsSqlTypeIdInterner()
      {
         if(@this.IsRegistered<ITypeIdInterner>())
            return @this;

         return @this.MsSqlSchemaContribution(MsSqlTypeIdInternerPersistence.SchemaCreationSql)
                     .Register(Singleton.For<ITypeIdInternerPersistence>()
                                        .CreatedBy((IMsSqlConnectionPool domainDatabase, MsSqlSqlLayerSchemaManager schemaManager, TimeProvider clock)
                                                      => new MsSqlTypeIdInternerPersistence(domainDatabase, schemaManager, clock)),
                               Singleton.For<ITypeIdInterner>()
                                        .CreatedBy((ITypeIdInternerPersistence persistence, ITypeMap typeMap) => TypeIdInterner.For(persistence, typeMap)));
      }
   }
}
