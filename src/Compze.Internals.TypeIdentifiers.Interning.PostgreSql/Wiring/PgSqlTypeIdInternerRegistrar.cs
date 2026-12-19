using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.Internals.Sql.PostgreSql.Connections;
using Compze.Internals.Sql.PostgreSql.Schema;
using Compze.Internals.Sql.PostgreSql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.PostgreSql._private;
using Compze.TypeIdentifiers;

namespace Compze.Internals.TypeIdentifiers.Interning.PostgreSql.Wiring;

///<summary>Registers the type-id interner on a container's PostgreSQL domain database: <see cref="PgSqlTypeIdInterner"/>.</summary>
public static class PgSqlTypeIdInternerRegistrar
{
   extension(IComponentRegistrar @this)
   {
      ///<summary>Registers the type-id interner, <see cref="ITypeIdInterner"/>, on the container's PostgreSQL domain database, unless an<br/>
      /// interner is registered already: it keeps its tables there, created with the database's schema, and reads and writes them on<br/>
      /// connections of its own. Called by each component that stores type ids, after the container has declared its domain database,<br/>
      /// such as with <c>PgSqlDomainDatabase(...)</c> of Compze.Sql.PostgreSql, and registered an <see cref="ITypeMap"/> and a <see cref="TimeProvider"/>.</summary>
      public IComponentRegistrar PgSqlTypeIdInterner()
      {
         if(@this.IsRegistered<ITypeIdInterner>())
            return @this;

         return @this.PgSqlSchemaContribution(PgSqlTypeIdInternerPersistence.SchemaCreationStatements)
                     .Register(Singleton.For<ITypeIdInternerPersistence>()
                                        .CreatedBy((IPgSqlConnectionPool domainDatabase, PgSqlSqlLayerSchemaManager schemaManager, TimeProvider clock)
                                                      => new PgSqlTypeIdInternerPersistence(domainDatabase, schemaManager, clock)),
                               Singleton.For<ITypeIdInterner>()
                                        .CreatedBy((ITypeIdInternerPersistence persistence, ITypeMap typeMap) => TypeIdInterner.For(persistence, typeMap)));
      }
   }
}
