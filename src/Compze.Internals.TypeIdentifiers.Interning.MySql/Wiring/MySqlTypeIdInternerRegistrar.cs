using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.Internals.Sql.MySql.Connections;
using Compze.Internals.Sql.MySql.Schema;
using Compze.Internals.Sql.MySql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.MySql._private;
using Compze.TypeIdentifiers;

namespace Compze.Internals.TypeIdentifiers.Interning.MySql.Wiring;

///<summary>Registers the type-id interner on a container's MySQL domain database: <see cref="MySqlTypeIdInterner"/>.</summary>
public static class MySqlTypeIdInternerRegistrar
{
   extension(IComponentRegistrar @this)
   {
      ///<summary>Registers the type-id interner, <see cref="ITypeIdInterner"/>, on the container's MySQL domain database, unless an<br/>
      /// interner is registered already: it keeps its tables there, created with the database's schema, and reads and writes them on<br/>
      /// connections of its own. Called by each component that stores type ids, after the container has declared its domain database,<br/>
      /// such as with <c>MySqlDomainDatabase(...)</c> of Compze.Sql.MySql, and registered an <see cref="ITypeMap"/> and a <see cref="TimeProvider"/>.</summary>
      public IComponentRegistrar MySqlTypeIdInterner()
      {
         if(@this.IsRegistered<ITypeIdInterner>())
            return @this;

         return @this.MySqlSchemaContribution(MySqlTypeIdInternerPersistence.SchemaCreationSql)
                     .Register(Singleton.For<ITypeIdInternerPersistence>()
                                        .CreatedBy((IMySqlConnectionPool domainDatabase, MySqlSqlLayerSchemaManager schemaManager, TimeProvider clock)
                                                      => new MySqlTypeIdInternerPersistence(domainDatabase, schemaManager, clock)),
                               Singleton.For<ITypeIdInterner>()
                                        .CreatedBy((ITypeIdInternerPersistence persistence, ITypeMap typeMap) => TypeIdInterner.For(persistence, typeMap)));
      }
   }
}
