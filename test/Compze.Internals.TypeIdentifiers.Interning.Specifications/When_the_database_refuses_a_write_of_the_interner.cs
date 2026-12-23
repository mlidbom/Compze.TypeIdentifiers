using System.Data.Common;
using System.Globalization;
using Compze.Internals.TypeIdentifiers.Interning.Specifications.TestInfrastructure;
using Compze.Must;
using Compze.TypeIdentifiers;
using static Compze.Must.MustActions;
using Names = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Names;
using Strings = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Strings;
using Types = Compze.Internals.TypeIdentifiers.Interning.TypeIdsTableSchema.Types;

namespace Compze.Internals.TypeIdentifiers.Interning.Specifications;

///<summary>What the interner stores of one type, it stores whole or not at all, whatever ends its writing: here a constraint that the<br/>
/// database refuses one of the writes by, as a process that is killed or a lost connection would end it between two of them.</summary>
public class When_the_database_refuses_a_write_of_the_interner : IDisposable
{
   readonly ITypeMap _map = new TypeMapBuilder().MapTypesFromAssemblyContaining<UserRegistered>().Build();
   readonly InternerOnAPooledDatabase _theInterner;

   public When_the_database_refuses_a_write_of_the_interner() => _theInterner = new InternerOnAPooledDatabase("refused-write", _map);

   public void Dispose() => _theInterner.Dispose();

   public class of_a_new_types_spelling : When_the_database_refuses_a_write_of_the_interner
   {
      readonly TypeId _newType;

      public of_a_new_types_spelling()
      {
         _newType = _map.GetId(typeof(UserRegistered));
         _theInterner.Persistence.EnsureInitialized();
         WhileTheDatabaseRefuses(Strings.TableName, $"{Strings.TypeId} < 0",
                                 () => Invoking(() => _theInterner.Interner.GetOrInternId(_newType)).Must().Throw<DbException>());
      }

      [EachDatabaseTheory] public void nothing_of_the_type_is_stored()
      {
         RowsOf(Types.TableName).Must().Be(0);
         RowsOf(Names.TableName).Must().Be(0);
      }

      [EachDatabaseTheory] public void the_next_deployment_interns_the_type()
      {
         var next = TypeIdInterner.For(_theInterner.Persistence, _map);
         next.GetTypeId(next.GetOrInternId(_newType)).Must().Be(_newType);
      }
   }

   public class of_a_types_new_current_name : When_the_database_refuses_a_write_of_the_interner
   {
      [EachDatabaseTheory] public void the_name_is_not_added_to_the_types_history()
      {
         var id = _theInterner.Interner.GetOrInternId(_map.GetId(typeof(UserRegistered)));

         WhileTheDatabaseRefuses(Types.TableName, $"{Types.CurrentName} <> 'Renamed'",
                                 () => Invoking(() => _theInterner.Persistence.MutateUnderWriteLock<object?>(session =>
                                 {
                                    session.RecordName(id, "Renamed");
                                    return null;
                                 })).Must().Throw<DbException>());

         RowsOf(Names.TableName).Must().Be(1);
      }
   }

   void WhileTheDatabaseRefuses(string table, string allRowsBut, Action action)
   {
      Execute($"ALTER TABLE {table} ADD CONSTRAINT RefusedByTheSpecification CHECK ({allRowsBut})");
      action();
      Execute($"ALTER TABLE {table} DROP CONSTRAINT RefusedByTheSpecification");
   }

   int RowsOf(string table) => Convert.ToInt32(Execute($"SELECT COUNT(*) FROM {table}"), CultureInfo.InvariantCulture);

   object? Execute(string sql)
   {
      using var connection = _theInterner.Database.OpenConnection();
      using var command = connection.CreateCommand();
      command.CommandText = sql;
      return command.ExecuteScalar();
   }
}
