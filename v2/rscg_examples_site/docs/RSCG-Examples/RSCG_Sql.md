---
sidebar_position: 2990
title: 299 - RSCG_Sql
description: Generating sql commands in C# from text 
slug: /RSCG_Sql
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveFilesToCode.mdx';

# RSCG_Sql  by Ignat Andrei


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/RSCG_Sql?label=RSCG_Sql)](https://www.nuget.org/packages/RSCG_Sql/)
[![GitHub last commit](https://img.shields.io/github/last-commit/ignatandrei/RSCG_Sql?label=updated)](https://github.com/ignatandrei/RSCG_Sql)
![GitHub Repo stars](https://img.shields.io/github/stars/ignatandrei/RSCG_Sql?style=social)

## Details

### Info
:::info

Name: **RSCG_Sql**

Roslyn incremental source generator that creates asynchronous database operations from SQL files.

Author: Ignat Andrei

NuGet: 
*https://www.nuget.org/packages/RSCG_Sql/*   


You can find more details at https://github.com/ignatandrei/RSCG_Sql

Source: https://github.com/ignatandrei/RSCG_Sql

:::

### Author
:::note
Ignat Andrei 
![Alt text](https://github.com/ignatandrei.png)
:::

## Original Readme
:::note

### RSCG_Sql

`RSCG_Sql.Generator` is a netstandard2.0 Roslyn incremental source generator that reads `.sql` files registered as `AdditionalFiles`. It parses each `GO`-separated batch with Microsoft ScriptDom and generates asynchronous methods in a `SqlCommands` class in the consuming project's `RootNamespace`. It emits one source file per SQL AdditionalFile, named using its relative folders and file name joined by underscores (for example, `Sql\Commands.sql` becomes `Sql_Commands.g.cs`). The tests and sample target .NET 10.

###### Install from NuGet

Install the published [`RSCG_Sql` package](https://www.nuget.org/packages/RSCG_Sql/2026.11.1.1516):

```powershell
dotnet add package RSCG_Sql --version 2026.11.1.1516
```

Or add it directly to your project:

```xml
<ItemGroup>
<PackageReference Include="RSCG_Sql" Version="2026.11.1.1516" />
<AdditionalFiles Include="Sql\Commands.sql" />
<CompilerVisibleProperty Include="MSBuildProjectDirectory" />
</ItemGroup>
```

The package includes the generator and its ScriptDom runtime under `analyzers/dotnet/cs`. For local development against this repository, reference the generator project as an analyzer and include the ScriptDom assembly:

```xml
<ProjectReference Include="..\RSCG_Sql.Generator\RSCG_Sql.Generator.csproj"
                  OutputItemType="Analyzer"
                  ReferenceOutputAssembly="false" />
<Analyzer Include="..\RSCG_Sql.Generator\bin\$(Configuration)\netstandard2.0\Microsoft.SqlServer.TransactSql.ScriptDom.dll" />
<AdditionalFiles Include="Sql\Commands.sql" />
<CompilerVisibleProperty Include="MSBuildProjectDirectory" />
```

Annotate each batch with a method name. `@Returns` names the row type for a `SELECT`; `@IdType` is required for inserts that return an identity:

```sql
-- @Name FindPerson
-- @Returns Person
SELECT id, name FROM people WHERE id = @id;
GO
-- @Name InsertPerson
-- @IdType long
INSERT INTO people(name) VALUES (@name);
SELECT last_insert_rowid();
```

Generated methods accept an already-open `DbConnection`, one argument for each SQL variable reference, and an optional `CancellationToken`. They do not open/close connections or create transactions. Annotated result rows are materialized with a public parameterless constructor and public writable properties matched to result column names without case sensitivity. `UPDATE` and `DELETE` batches return the sum of affected rows; non-query DDL batches return `Task`.

###### Supported syntax and mappings

- Batches are separated by a standalone `GO` line; SQL comments use `--`.
- Supported operation forms are `SELECT` with `@Returns`, `INSERT` with `@IdType` and a recognized identity expression, `UPDATE`/`DELETE`, and non-query statements such as DDL. Each batch produces one method.
- Identity expressions recognized by the generator are SQL Server `@@IDENTITY`, `SCOPE_IDENTITY()`, `IDENT_CURRENT(...)`, and `OUTPUT INSERTED.ID`; SQLite `last_insert_rowid()`; and PostgreSQL `currval(...)`. Only SQLite is covered by integration tests.
- SQL declaration types map naturally: integer, bigint, smallint, tinyint, bit, uniqueidentifier, decimal/numeric/money, float/real, date/datetime, time, binary, and character/text types map to their corresponding C# primitives, `Guid`, `DateTime`, `TimeSpan`, `byte[]`, and `string`. Types the generator cannot infer use `object?`.
- SQL dialect extensions must be accepted by the SQL Server ScriptDom parser. Malformed batches, missing/invalid annotations, unsupported identity forms, ambiguous result sets, and duplicate method names produce compiler errors rather than generated fallback behavior.

###### Build and tests

```powershell
dotnet build RSCG_Sql.slnx
dotnet test RSCG_Sql.Tests\RSCG_Sql.Tests.csproj
```

The test project executes generated methods against an in-memory SQLite database. `RSCG_Sql.Sample` is a runnable console consumer demonstrating the same integration.


:::

### About
:::note

Generating sql commands in C# from text 


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **RSCG_Sql**
```xml showLineNumbers {12}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.14" />
    <PackageReference Include="RSCG_Sql" Version="2026.11.1.1516" />
  </ItemGroup>

  <ItemGroup>
    <CompilerVisibleProperty Include="MSBuildProjectDirectory" />
    <AdditionalFiles Include="Sql\Commands.sql" />
  </ItemGroup>
	<PropertyGroup>
		<EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
		<CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
	</PropertyGroup>
</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\RSCG_Sql\src\RSCG_Sql.Sample\Program.cs" label="Program.cs" >

  This is the use of **RSCG_Sql** in *Program.cs*

```csharp showLineNumbers 
using Microsoft.Data.Sqlite;
using RSCG_Sql.Sample;

await using var connection = new SqliteConnection("Data Source=:memory:");
await connection.OpenAsync();

await SqlCommands.CreatePeopleAsync(connection);
var id = await SqlCommands.InsertPersonAsync(connection, "Grace");
var people = await SqlCommands.GetPeopleAsync(connection);

Console.WriteLine($"Inserted person {id}: {people[0].Name}");

public sealed class Person
{
    public long Id \{ get; set; }
    public string Name \{ get; set; \} = string.Empty;
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\RSCG_Sql\src\RSCG_Sql.Sample\Sql\Commands.sql" label="Commands.sql" >

  This is the use of **RSCG_Sql** in *Commands.sql*

```csharp showLineNumbers 
-- @Name CreatePeople
CREATE TABLE people (id INTEGER PRIMARY KEY, name TEXT NOT NULL);
GO
-- @Name InsertPerson
-- @IdType long
INSERT INTO people(name) VALUES (@name);
SELECT last_insert_rowid();
GO
-- @Name GetPeople
-- @Returns Person
SELECT id AS Id, name AS Name FROM people;

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\RSCG_Sql\src\RSCG_Sql.Sample\obj\GX\RSCG_Sql.Generator\RSCG_Sql.Generator.SqlCommandGenerator\Sql_Commands.g.cs" label="Sql_Commands.g.cs" >
```csharp showLineNumbers 
// <auto-generated />
#nullable enable
namespace RSCG_Sql.Sample;

public static partial class SqlCommands
{
    public static async global::System.Threading.Tasks.Task CreatePeopleAsync(global::System.Data.Common.DbConnection connection, global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (connection.State != global::System.Data.ConnectionState.Open)
        {
            throw new global::System.InvalidOperationException("The supplied DbConnection must already be open.");
        }
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "CREATE TABLE people (id INTEGER PRIMARY KEY, name TEXT NOT NULL);";
            var rows = await command.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
        }
    }

    public static async global::System.Threading.Tasks.Task<long> InsertPersonAsync(global::System.Data.Common.DbConnection connection, object? name, global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (connection.State != global::System.Data.ConnectionState.Open)
        {
            throw new global::System.InvalidOperationException("The supplied DbConnection must already be open.");
        }
        object? insertedValue;
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "INSERT INTO people(name) VALUES (@name);\nSELECT last_insert_rowid();";
            var sqlParameter_0 = command.CreateParameter();
            sqlParameter_0.ParameterName = "@name";
            sqlParameter_0.Value = (object?)name ?? global::System.DBNull.Value;
            command.Parameters.Add(sqlParameter_0);
            insertedValue = await command.ExecuteScalarAsync(cancellationToken).ConfigureAwait(false);
        }
        if (insertedValue is null || insertedValue is global::System.DBNull) throw new global::System.InvalidOperationException("The identity query did not return a value.");
        var insertedId = ConvertResult<long>(insertedValue);
        return insertedId;
    }

    public static async global::System.Threading.Tasks.Task<Person[]> GetPeopleAsync(global::System.Data.Common.DbConnection connection, global::System.Threading.CancellationToken cancellationToken = default)
    {
        if (connection.State != global::System.Data.ConnectionState.Open)
        {
            throw new global::System.InvalidOperationException("The supplied DbConnection must already be open.");
        }
        var results = new global::System.Collections.Generic.List<Person>();
        await using (var command = connection.CreateCommand())
        {
            command.CommandText = "SELECT id AS Id, name AS Name FROM people;";
            await using var reader = await command.ExecuteReaderAsync(cancellationToken).ConfigureAwait(false);
            while (reader.FieldCount == 0)
            {
                if (!await reader.NextResultAsync(cancellationToken).ConfigureAwait(false))
                    throw new global::System.InvalidOperationException("The annotated SELECT did not return a result set.");
            }
            while (await reader.ReadAsync(cancellationToken).ConfigureAwait(false))
            {
                var item = (Person)global::System.Activator.CreateInstance(typeof(Person))!;
                for (var column = 0; column < reader.FieldCount; column++)
                {
                    switch (column)
                    {
                        case 0:
                            if (!await reader.IsDBNullAsync(column, cancellationToken).ConfigureAwait(false))
                            {
                                item.Id = global::System.Convert.ToInt64(reader.GetValue(column), global::System.Globalization.CultureInfo.InvariantCulture)!;
                            }
                            break;
                        case 1:
                            if (await reader.IsDBNullAsync(column, cancellationToken).ConfigureAwait(false))
                                item.Name = default!;
                            else
                            {
                                item.Name = global::System.Convert.ToString(reader.GetValue(column), global::System.Globalization.CultureInfo.InvariantCulture)!;
                            }
                            break;
                        default:
                            throw new global::System.InvalidOperationException($"The SELECT returned an unmapped column at ordinal {column}.");
                    }
                }
                results.Add(item);
            }
            while (await reader.NextResultAsync(cancellationToken).ConfigureAwait(false)) \{ }
        }
        return results.ToArray();
    }

    private static T ConvertResult<T>(object value)
    {
        if (typeof(T) == typeof(global::System.Guid)) return (T)(object)global::System.Guid.Parse(global::System.Convert.ToString(value, global::System.Globalization.CultureInfo.InvariantCulture)!);
        return (T)global::System.Convert.ChangeType(value, typeof(T), global::System.Globalization.CultureInfo.InvariantCulture)!;
    }

}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project RSCG_Sql ](/sources/RSCG_Sql.zip)

:::


### Share RSCG_Sql 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql&quote=RSCG_Sql" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql&text=RSCG_Sql:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql&title=RSCG_Sql" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql&title=RSCG_Sql&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FRSCG_Sql" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/RSCG_Sql

<SameCategory />

