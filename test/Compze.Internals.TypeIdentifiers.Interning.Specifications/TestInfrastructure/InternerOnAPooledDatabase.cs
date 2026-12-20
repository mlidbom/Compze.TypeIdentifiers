using Compze.DbPool;
using Compze.DbPool.MicrosoftSql;
using Compze.DbPool.MySql;
using Compze.DbPool.PostgreSql;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.DependencyInjection.Autofac;
using Compze.DependencyInjection.Microsoft;
using Compze.Sql.MicrosoftSql.Testing;
using Compze.Sql.MicrosoftSql.Wiring;
using Compze.Sql.MySql.Testing;
using Compze.Sql.MySql.Wiring;
using Compze.Sql.PostgreSql.Testing;
using Compze.Sql.PostgreSql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.MicrosoftSql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.MySql.Wiring;
using Compze.Internals.TypeIdentifiers.Interning.PostgreSql.Wiring;
using Compze.TypeIdentifiers;

namespace Compze.Internals.TypeIdentifiers.Interning.Specifications.TestInfrastructure;

///<summary>The type-id interner of the running fact's combination, <see cref="EachDatabaseTheoryAttribute"/>: registered in a container of<br/>
/// the combination's, on the container's domain database, a database of the combination's server, which a DbPool of its own lends it<br/>
/// for <c>reservationName</c>, and shares with the container's test databases, so that a fact can work on the database itself too.</summary>
sealed class InternerOnAPooledDatabase : IDisposable
{
   readonly IDbPool _pool;

   ///<summary>The interner over the database, which <paramref name="typeMap"/> identifies types for, and whose clock is <paramref name="clock"/>,<br/>
   /// or the system's.</summary>
   internal InternerOnAPooledDatabase(string reservationName, ITypeMap typeMap, TimeProvider? clock = null)
   {
      var builder = NewContainerBuilder();
      builder.Registrar.Register(Singleton.For<ITypeMap>().Instance(typeMap),
                                 Singleton.For<TimeProvider>().Instance(clock ?? TimeProvider.System));
      switch(EachDatabaseTheoryAttribute.Database)
      {
         case TestInfrastructure.Database.MsSql:
            var msSql = IDbPool.MsSql();
            _pool = msSql;
            var msSqlDatabase = msSql.DatabaseFor(reservationName);
            Database = msSqlDatabase;
            builder.Registrar.MsSqlTestDatabaseSharedByAnotherProcess(reservationName, msSqlDatabase.SharedWithAnotherProcess()).MsSqlDomainDatabase(reservationName).MsSqlTypeIdInterner();
            break;
         case TestInfrastructure.Database.MySql:
            var mySql = IDbPool.MySql();
            _pool = mySql;
            var mySqlDatabase = mySql.DatabaseFor(reservationName);
            Database = mySqlDatabase;
            builder.Registrar.MySqlTestDatabaseSharedByAnotherProcess(reservationName, mySqlDatabase.SharedWithAnotherProcess()).MySqlDomainDatabase(reservationName).MySqlTypeIdInterner();
            break;
         case TestInfrastructure.Database.PgSql:
            var pgSql = IDbPool.PgSql();
            _pool = pgSql;
            var pgSqlDatabase = pgSql.DatabaseFor(reservationName);
            Database = pgSqlDatabase;
            builder.Registrar.PgSqlTestDatabaseSharedByAnotherProcess(reservationName, pgSqlDatabase.SharedWithAnotherProcess()).PgSqlDomainDatabase(reservationName).PgSqlTypeIdInterner();
            break;
         default:
            throw new InvalidOperationException($"{EachDatabaseTheoryAttribute.Database} is no database the interner keeps its tables in.");
      }

      Container = builder.Build();
   }

   ///<summary>The container the interner is registered in.</summary>
   internal IDependencyInjectionContainer Container { get; }

   ///<summary>The database the DbPool lent the interner.</summary>
   internal IReservedDatabase Database { get; }

   internal ITypeIdInterner Interner => Container.RootResolver.Resolve<ITypeIdInterner>();

   internal ITypeIdInternerPersistence Persistence => Container.RootResolver.Resolve<ITypeIdInternerPersistence>();

   public void Dispose()
   {
      Container.Dispose();
      _pool.Dispose();
   }

   static IContainerBuilder NewContainerBuilder() => EachDatabaseTheoryAttribute.Container switch
   {
      TestInfrastructure.Container.Microsoft => new MicrosoftContainerBuilder(),
      TestInfrastructure.Container.Autofac => new AutofacContainerBuilder(),
      _ => throw new InvalidOperationException($"{EachDatabaseTheoryAttribute.Container} is no container the interner is registered in.")
   };
}
