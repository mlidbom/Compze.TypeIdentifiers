using System.Runtime.CompilerServices;
using Compze.xUnitMatrix;

// ReSharper disable ExplicitCallerInfoArgument

namespace Compze.Internals.TypeIdentifiers.Interning.Specifications.TestInfrastructure;

///<summary>Runs a fact once for each combination that the combinations file lists: the database the type-id interner keeps its tables in,<br/>
/// and the dependency injection container it is registered in.</summary>
///<remarks>The file is <c>TestUsingDatabasesAndContainers</c>, beside this project's file, whose lines are <c>Database:Container</c>, such as<br/>
/// <c>MySql:Microsoft</c>. Git ignores it, so that each checkout chooses its own; the first build makes it from<br/>
/// <c>TestUsingDatabasesAndContainers.example</c>, which lists every combination, and copies it to the output folder, where it is read.</remarks>
public sealed class EachDatabaseTheoryAttribute(
   [CallerFilePath] string? sourceFilePath = null,
   [CallerLineNumber] int sourceLineNumber = -1)
   : MatrixTheoryAttribute<Database, Container>(
      configurationFileName: "TestUsingDatabasesAndContainers",
      sourceFilePath: sourceFilePath,
      sourceLineNumber: sourceLineNumber)
{
   ///<summary>The database of the combination the running fact runs on.</summary>
   public static Database Database => CurrentDimensionValue1;

   ///<summary>The dependency injection container of the combination the running fact runs on.</summary>
   public static Container Container => CurrentDimensionValue2;
}

///<summary>The database servers the interner keeps its tables in, as the combinations file names them.</summary>
public enum Database
{
   MsSql = 1,
   MySql = 2,
   PgSql = 3
}

///<summary>The dependency injection containers the interner is registered in, as the combinations file names them.</summary>
public enum Container
{
   Microsoft = 1,
   Autofac = 2
}
