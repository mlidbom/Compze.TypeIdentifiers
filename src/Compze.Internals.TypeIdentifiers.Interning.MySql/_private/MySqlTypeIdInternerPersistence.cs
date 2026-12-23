using System.Globalization;
using System.Transactions;
using Compze.Internals.Sql.Common.Commands;
using Compze.Internals.Sql.Common.ProcessLocks;
using Compze.Internals.Sql.MySql.Commands;
using Compze.Internals.Sql.MySql.Connections;
using Compze.Internals.Sql.MySql.Schema;
using Types = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Types;
using Strings = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Strings;
using Names = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Names;

namespace Compze.Internals.TypeIdentifiers.Interning.MySql._private;

partial class MySqlTypeIdInternerPersistence(IMySqlConnectionPool databasesConnectionPool, MySqlSqlLayerSchemaManager schemaManager, TimeProvider clock) : ITypeIdInternerPersistence
{
   ///<summary>The interner's pool of its own on the database, of at most <see cref="MaxConnectionsOfItsPool"/> connections: its probes<br/>
   /// and loads run outside any ambient transaction, and inside units of work, when a unit of work stores a type new to the database.<br/>
   /// From the pool of the units of work, a unit of work that holds a taggregate's lock and probes would wait for a connection while the<br/>
   /// units of work waiting for that lock hold every one: see <see cref="IMySqlConnectionPool.CreateDedicatedPool"/>.</summary>
   readonly IMySqlConnectionPool _connectionPool = databasesConnectionPool.CreateDedicatedPool(ApplicationNameOfItsConnections, MaxConnectionsOfItsPool);

   ///<summary>The lock serializing the interner's writes across every process using the database: a named lock, held by a session of<br/>
   /// the write lock's own driver pool, which releases it before the session goes back: see <see cref="SessionScopedLock{TConnection}"/>.</summary>
   readonly SessionScopedLock<ICompzeMySqlConnection> _writeLock = databasesConnectionPool.CreateSessionScopedLock(ApplicationNameOfTheWriteLocksSessions, TakeTheWriteLock, ReleaseTheWriteLock);

   ///<summary>The name the database server shows for the connections of the interner's pool.</summary>
   const string ApplicationNameOfItsConnections = "Compze type id interner";

   ///<summary>The name the database server shows for the sessions that hold <see cref="_writeLock"/>: one of their own, so that a count of<br/>
   /// the server's sessions tells them from those of the interner's pool.</summary>
   const string ApplicationNameOfTheWriteLocksSessions = "Compze type id interner write lock";

   ///<summary>The size of the interner's pool: two connections, so that one probe needn't wait for another.</summary>
   const int MaxConnectionsOfItsPool = 2;

   readonly MySqlSqlLayerSchemaManager _schemaManager = schemaManager;
   readonly TimeProvider _clock = clock;

   ///<summary>The name of <see cref="_writeLock"/>.</summary>
   const string LockResource = "Compze.TypeIdInterner.Write";

   public void EnsureInitialized() => _schemaManager.EnsureSchemaInitialized();

   public InternerSnapshot LoadAll() => OutsideAnyTransaction(() => _connectionPool.UseConnection(LoadAll));

   static InternerSnapshot LoadAll(ICompzeMySqlConnection connection)
   {
      var types = connection.ReadRows(command =>
         command.SetCommandText($"SELECT {Types.Id}, {Types.CurrentName} FROM {Types.TableName}"),
                                      reader => (reader.GetInt32(0), reader.GetString(1)));

      var spellings = connection.ReadRows(command =>
         command.SetCommandText($"SELECT {Strings.TypeId}, {Strings.TypeString} FROM {Strings.TableName}"),
                                          reader => (reader.GetInt32(0), reader.GetString(1)));

      return new InternerSnapshot(types, spellings);
   }

   public int? FindIdBySpelling(string spelling) => OutsideAnyTransaction(() =>
      _connectionPool.UseConnection(connection => FindBySpelling(connection, spelling)));

   /// <summary>Compares <paramref name="spelling"/> exactly, including on older tables with the database default collation.<br/>
   /// Checking the byte length also distinguishes trailing spaces that the collation pads during comparison.</summary>
   static int? FindBySpelling(ICompzeMySqlConnection connection, string spelling) => connection.UseCommand(command =>
      NullableInt(command.SetCommandText($"""
                                         SELECT {Strings.TypeId} FROM {Strings.TableName}
                                         WHERE {Strings.TypeString} COLLATE {SpellingCollation} = @{Strings.TypeString}
                                           AND OCTET_LENGTH({Strings.TypeString}) = OCTET_LENGTH(@{Strings.TypeString}) LIMIT 1
                                         """)
                         .AddMediumTextParameter(Strings.TypeString, spelling)
                         .ExecuteScalar()));

   static int? NullableInt(object? scalar) => scalar is null or DBNull ? null : Convert.ToInt32(scalar, CultureInfo.InvariantCulture);
   static int NonNullInt(object? scalar) => Convert.ToInt32(scalar, CultureInfo.InvariantCulture);

   ///<summary>Runs <paramref name="read"/> with the ambient transaction suppressed, so that what the interner reads takes no part in<br/>
   /// the unit of work it is read in.</summary>
   static TResult OutsideAnyTransaction<TResult>(Func<TResult> read)
   {
      using var outsideAnyTransaction = new TransactionScope(TransactionScopeOption.Suppress, TransactionScopeAsyncFlowOption.Enabled);
      var result = read();
      outsideAnyTransaction.Complete();
      return result;
   }

   public T MutateUnderWriteLock<T>(Func<IInternerWriteSession, T> work) => _writeLock.RunWithLockHeld(session => work(new WriteSession(session, _clock)));

   static void TakeTheWriteLock(ICompzeMySqlConnection session)
   {
      //performance: MySQL's lock names are server-wide, so this lock serializes the interner writes of every database on the server,
      //   not only this one's. MySqlDatabaseProcessLocks and MySqlSqlLayerSchemaManager scope their lock names with the database's.
      var lockResult = session.UseCommand(command =>
         NullableInt(command.SetCommandText("SELECT GET_LOCK(@resource, -1)")
                            .AddVarcharParameter("resource", 64, LockResource)
                            .ExecuteScalar()));
      if(lockResult != 1) throw new InvalidOperationException($"Could not acquire the interner write lock '{LockResource}'. GET_LOCK returned {lockResult?.ToString(CultureInfo.InvariantCulture) ?? "NULL"}.");
   }

   static void ReleaseTheWriteLock(ICompzeMySqlConnection session) => session.UseCommand(command =>
      command.SetCommandText("SELECT RELEASE_LOCK(@resource)")
             .AddVarcharParameter("resource", 64, LockResource)
             .ExecuteNonQuery());

   sealed class WriteSession(ICompzeMySqlConnection connection, TimeProvider clock) : IInternerWriteSession
   {
      readonly ICompzeMySqlConnection _connection = connection;
      readonly TimeProvider _clock = clock;

      public InternerSnapshot LoadAll() => MySqlTypeIdInternerPersistence.LoadAll(_connection);

      public int? FindBySpelling(string spelling) => MySqlTypeIdInternerPersistence.FindBySpelling(_connection, spelling);

      public string? FindCurrentName(int typeId) => _connection.UseCommand(command =>
         command.SetCommandText($"SELECT {Types.CurrentName} FROM {Types.TableName} WHERE {Types.Id} = @{Types.Id}")
                .AddParameter(Types.Id, typeId)
                .ExecuteScalar() as string);

      ///<summary>One transaction: a type left without its spelling would be refused from then on. When one of its statements fails, MySQL<br/>
      /// carries out none of those after it, and rolls the transaction back as <see cref="SessionScopedLock{TConnection}"/> discards the session.</summary>
      public int InsertType(string fullyQualifiedName, string spelling) => _connection.UseCommand(command =>
         NonNullInt(command.SetCommandText($"""
                                            START TRANSACTION;
                                            INSERT INTO {Types.TableName} ({Types.CurrentName}) VALUES (@{Types.CurrentName});
                                            INSERT INTO {Strings.TableName} ({Strings.TypeString}, {Strings.TypeId}, {Strings.FirstSeenUtc}) VALUES (@{Strings.TypeString}, LAST_INSERT_ID(), @{Strings.FirstSeenUtc});
                                            INSERT INTO {Names.TableName} ({Names.TypeId}, {Names.Seq}, {Names.FullyQualifiedName}, {Names.FirstSeenUtc}) VALUES (LAST_INSERT_ID(), 1, @{Types.CurrentName}, @{Strings.FirstSeenUtc});
                                            COMMIT;
                                            SELECT LAST_INSERT_ID();
                                            """)
                           .AddMediumTextParameter(Types.CurrentName, fullyQualifiedName)
                           .AddMediumTextParameter(Strings.TypeString, spelling)
                           .AddDateTime2Parameter(Strings.FirstSeenUtc, _clock.GetUtcNow().UtcDateTime)
                           .ExecuteScalar()));

      public void AddSpelling(int typeId, string spelling) => _connection.UseCommand(command =>
         command.SetCommandText($"INSERT INTO {Strings.TableName} ({Strings.TypeString}, {Strings.TypeId}, {Strings.FirstSeenUtc}) VALUES (@{Strings.TypeString}, @{Strings.TypeId}, @{Strings.FirstSeenUtc})")
                .AddMediumTextParameter(Strings.TypeString, spelling)
                .AddParameter(Strings.TypeId, typeId)
                .AddDateTime2Parameter(Strings.FirstSeenUtc, _clock.GetUtcNow().UtcDateTime)
                .ExecuteNonQuery());

      ///<summary>One transaction, as <see cref="InsertType"/>'s is.</summary>
      public void RecordName(int typeId, string fullyQualifiedName) => _connection.UseCommand(command =>
         command.SetCommandText($"""
                                 START TRANSACTION;
                                 INSERT INTO {Names.TableName} ({Names.TypeId}, {Names.Seq}, {Names.FullyQualifiedName}, {Names.FirstSeenUtc}) SELECT @{Names.TypeId}, COALESCE(MAX({Names.Seq}), 0) + 1, @{Names.FullyQualifiedName}, @{Names.FirstSeenUtc} FROM {Names.TableName} WHERE {Names.TypeId} = @{Names.TypeId};
                                 UPDATE {Types.TableName} SET {Types.CurrentName} = @{Names.FullyQualifiedName} WHERE {Types.Id} = @{Names.TypeId};
                                 COMMIT;
                                 """)
                .AddParameter(Names.TypeId, typeId)
                .AddMediumTextParameter(Names.FullyQualifiedName, fullyQualifiedName)
                .AddDateTime2Parameter(Names.FirstSeenUtc, _clock.GetUtcNow().UtcDateTime)
                .ExecuteNonQuery());
   }
}
