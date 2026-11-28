---
sidebar_position: 3030
title: 303 - DapperFluentMap
description: Generating Dapper.FluentMap map registration and supported row materializers at build time.
slug: /DapperFluentMap
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveMapper.mdx';

# DapperFluentMap  by rodri-oliveira-dev


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/FluentMap.Generators?label=FluentMap.Generators)](https://www.nuget.org/packages/FluentMap.Generators/)
[![GitHub last commit](https://img.shields.io/github/last-commit/rodri-oliveira-dev/Dapper-FluentMap?label=updated)](https://github.com/rodri-oliveira-dev/Dapper-FluentMap)
![GitHub Repo stars](https://img.shields.io/github/stars/rodri-oliveira-dev/Dapper-FluentMap?style=social)

## Details

### Info
:::info

Name: **DapperFluentMap**

Roslyn source generators for Dapper.FluentMap that generate supported map registration and materialization helpers at build time.

Author: rodri-oliveira-dev

NuGet: 
*https://www.nuget.org/packages/FluentMap.Generators/*   


You can find more details at https://github.com/rodri-oliveira-dev/Dapper-FluentMap

Source: https://github.com/rodri-oliveira-dev/Dapper-FluentMap

:::

### Author
:::note
rodri-oliveira-dev 
![Alt text](https://github.com/rodri-oliveira-dev.png)
:::

## Original Readme
:::note

### FluentMap

<p align="center">
  <img src="website/public/social/fluentmap-social.png" alt="Dapper FluentMap — Map your data. Keep your models clean." width="1200" />
</p>

<p align="center"><strong>Map your data. Keep your models clean.</strong></p>

<p align="center">
  English · <a href="README.pt-BR.md">Português (Brasil)</a>
</p>

<p align="center">
  <a href="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/actions/workflows/ci.yml"><img alt="CI" src="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/actions/workflows/ci.yml/badge.svg?branch=main"/></a>
  <a href="https://www.nuget.org/packages/Dapper.FluentMap"><img alt="NuGet" src="https://img.shields.io/nuget/v/Dapper.FluentMap?logo=nuget" /></a>
  <a href="LICENSE"><img alt="License: MIT" src="https://img.shields.io/github/license/rodri-oliveira-dev/Dapper-FluentMap" /></a>
  <a href="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/stargazers"><img alt="GitHub stars" src="https://img.shields.io/github/stars/rodri-oliveira-dev/Dapper-FluentMap?style=flat&amp;logo=github" /></a>
</p>
<p align="center">
  <a href="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/actions/workflows/codeql.yml"><img alt="CodeQL" src="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/actions/workflows/codeql.yml/badge.svg?branch=main" /></a>
  <a href="https://sonarcloud.io/summary/new_code?id=rodri-oliveira-dev_Dapper-FluentMap"><img alt="Quality Gate" src="https://sonarcloud.io/api/project_badges/measure?project=rodri-oliveira-dev_Dapper-FluentMap&amp;metric=alert_status" /></a>
  <a href="https://sonarcloud.io/summary/new_code?id=rodri-oliveira-dev_Dapper-FluentMap"><img alt="Coverage" src="https://sonarcloud.io/api/project_badges/measure?project=rodri-oliveira-dev_Dapper-FluentMap&amp;metric=coverage" /></a>
</p>

<p align="center">
  <a href="website/src/content/docs/getting-started/index.md">Getting Started</a> ·
  <a href="website/src/content/docs/index.mdx">Documentation</a> ·
  <a href="https://www.nuget.org/packages/Dapper.FluentMap">NuGet</a> ·
  <a href="website/src/content/docs/examples/index.md">Examples</a> ·
  <a href="https://github.com/rodri-oliveira-dev/Dapper-FluentMap/releases">GitHub Releases</a> ·
  <a href="#contributing">Contributing</a>
</p>

FluentMap provides fluent, strongly typed mappings for applications that use [Dapper](https://github.com/DapperLib/Dapper). It connects .NET properties to database columns without adding persistence attributes to domain entities.

FluentMap complements Dapper; it does not replace it and is not a full ORM. SQL, connections, transactions, migrations, and entity tracking remain outside its scope.

> **Version status:** `3.6.0` is the latest published stable release. The repository is configured for `3.6.1`, which is the next release being prepared and is not published yet. Until publication, unversioned installation commands resolve to the latest version available on the selected package source.

###### Why FluentMap?

Imagine a .NET application with a `Customer` entity whose properties are `Id` and `Name`, while its database returns `customer_id` and `customer_name`. FluentMap keeps those physical column names in a dedicated, strongly typed map instead of coupling the entity to persistence details.

That gives you:

- cleaner domain models;
- strongly typed configuration;
- explicit, reusable mappings;
- direct integration with Dapper;
- support for reusable conventions;
- better organization of persistence code.

###### Quick Start

Install the core package and, for this self-contained SQLite example, the database provider:

```bash
dotnet add package Dapper.FluentMap
dotnet add package Microsoft.Data.Sqlite
```

Define the entity and its map, register it once during startup, then query normally with Dapper:

```csharp
using Dapper;
using Dapper.FluentMap;
using Dapper.FluentMap.Mapping;
using Microsoft.Data.Sqlite;

FluentMapper.Initialize(config => config.AddMap<CustomerMap>());
FluentMapper.Validate();

using var connection = new SqliteConnection("Data Source=:memory:");
var customer = connection.QuerySingle<Customer>(
    "SELECT 7 AS customer_id, 'Ada' AS customer_name;");

public sealed class Customer
{
    public int Id \{ get; set; }
    public string Name \{ get; set; \} = string.Empty;
}

public sealed class CustomerMap : EntityMap<Customer>
{
    public CustomerMap()
    {
        Map(customer => customer.Id).ToColumn("customer_id");
        Map(customer => customer.Name).ToColumn("customer_name");
    }
}
```

Initialize the global configuration before concurrent queries and treat it as read-only afterward. See the [Quick Start source](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/getting-started/quick-start.md) if the planned portal is not yet deployed.

###### Key Features

| Feature | Scope | Learn more |
| --- | --- | --- |
| Explicit property mapping | Core | [`EntityMap<T>` and property mapping](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/concepts/property-mapping.md) |
| Naming conventions | Core | [Conventions](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/concepts/mapping-conventions.md) |
| Immutable objects | Core | [Immutable objects](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/advanced/immutable-objects.md) |
| Mapping profiles | Core | [Mapping profiles](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/advanced/mapping-profiles.md) |
| Runtime isolation | Core | [`FluentMapRuntime`](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/advanced/runtime-isolation.md) |
| Dependency Injection | Optional package | [DI integration](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/integrations/dependency-injection.md) |
| Dommel integration | Optional package | [Dommel integration](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/integrations/dommel.md) |
| Source generators | Optional package | [Source generators](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/integrations/source-generators.md) |
| Roslyn analyzers | Optional package | [Roslyn analyzers](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/integrations/roslyn-analyzers.md) |

The repository-local [usage guide](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/USAGE.md) remains available as a fallback for detailed API examples.

###### Packages

| Package | Purpose |
| --- | --- |
| [`Dapper.FluentMap`](https://www.nuget.org/packages/Dapper.FluentMap) | Core mapping, conventions, profiles, materialization, and runtime APIs. |
| [`Dapper.FluentMap.Dommel`](https://www.nuget.org/packages/Dapper.FluentMap.Dommel) | Optional Dommel metadata and persistence integration. |
| [`FluentMap.DependencyInjection`](https://www.nuget.org/packages/FluentMap.DependencyInjection) | Registration of immutable configuration and isolated runtimes with Microsoft DI. |
| [`FluentMap.Analyzers`](https://www.nuget.org/packages/FluentMap.Analyzers) | Roslyn diagnostics for statically detectable mapping problems. |
| [`FluentMap.Generators`](https://www.nuget.org/packages/FluentMap.Generators) | Generated map registration and supported materializers. |

Package IDs are distribution identities. Assemblies, namespaces, and public APIs remain under `Dapper.FluentMap.*` where documented.

The current compatibility contract requires Dapper `[2.1.89,3.0.0)`. This is a minimum-version range, not an exact pin: consumers may resolve a compatible Dapper 2.x release at or above `2.1.89`. See [Compatibility](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/COMPATIBILITY.md) and [Migration](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/MIGRATION.md) before upgrading an application that still uses Dapper `2.1.79`.

###### Documentation

The bilingual documentation portal is planned for `https://rodri-oliveira-dev.github.io/Dapper-FluentMap/`. Until its deployment is confirmed, use the linked repository-local sources as fallbacks.

| Topic | Portal source | Repository guide |
| --- | --- | --- |
| Getting Started | [Start here](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/getting-started/index.md) | [Quick Start](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/getting-started/quick-start.md) |
| Basic Mapping | [Property mapping](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/concepts/property-mapping.md) | [Usage guide](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/USAGE.md) |
| Advanced Mapping | [Advanced mapping](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/advanced/index.md) | [Usage guide](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/USAGE.md) |
| Integrations | [Integrations](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/integrations/index.md) | [Package overview](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/reference/package-overview.md) |
| Examples | [Examples](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/examples/index.md) | [SQLite example](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/examples/sqlite.md) |
| Migration Guide | [Migration](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/migration/index.md) | [MIGRATION.md](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/MIGRATION.md) |
| Compatibility | [Compatibility matrix](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/reference/compatibility-matrix.md) | [COMPATIBILITY.md](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/COMPATIBILITY.md) |
| API Reference | [API overview](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/reference/api-overview.md) | [Configuration reference](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/src/content/docs/reference/configuration-reference.md) |

###### Project Status

FluentMap is actively maintained. The 3.x line preserves the main historical contracts—including `EntityMap<T>`, `FluentMapper.Initialize(...)`, and the Dapper type-map bridge—while newer capabilities remain opt-in. Review the [compatibility documentation](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/COMPATIBILITY.md) before upgrading.

For published versions and release history, see [GitHub Releases](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/releases) and the [changelog](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/CHANGELOG.md).

###### Contributing

Contributions are welcome. You can [report a bug or suggest an improvement](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/issues/new/choose), help improve the [documentation](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/website/README.md), or submit a focused [pull request](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/pulls).

If FluentMap helps your project, consider giving the repository a [GitHub star](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/stargazers).

###### License

FluentMap is licensed under the [MIT License](https://github.com/rodri-oliveira-dev/Dapper-FluentMap/LICENSE).


:::

### About
:::note

Generating Dapper.FluentMap map registration and supported row materializers at build time.


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **DapperFluentMap**
```xml showLineNumbers {12}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Dapper.FluentMap" Version="3.6.1" />
    <PackageReference Include="FluentMap.Generators" Version="3.6.1" />
    <PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.14" />
  </ItemGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>
</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DapperFluentMap\src\DapperFluentMapDemo\DapperFluentMapDemo.csproj" label="DapperFluentMapDemo.csproj" >

  This is the use of **DapperFluentMap** in *DapperFluentMapDemo.csproj*

```csharp showLineNumbers 
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Dapper.FluentMap" Version="3.6.1" />
    <PackageReference Include="FluentMap.Generators" Version="3.6.1" />
    <PackageReference Include="Microsoft.Data.Sqlite" Version="10.0.14" />
  </ItemGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>
</Project>

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DapperFluentMap\src\DapperFluentMapDemo\Program.cs" label="Program.cs" >

  This is the use of **DapperFluentMap** in *Program.cs*

```csharp showLineNumbers 
using Dapper.FluentMap;
using Microsoft.Data.Sqlite;

FluentMapper.Initialize(config => config.AddGeneratedMappings());
FluentMapper.Validate();

using var connection = new SqliteConnection("Data Source=:memory:");
connection.Open();

var customer = connection.QueryMappedSingle<Customer>(
    "SELECT 42 AS customer_id, 'Ada Lovelace' AS customer_name;");

Console.WriteLine($"{customer.Id}: {customer.Name}");

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DapperFluentMap\src\DapperFluentMapDemo\Customer.cs" label="Customer.cs" >

  This is the use of **DapperFluentMap** in *Customer.cs*

```csharp showLineNumbers 
public sealed class Customer
{
    public int Id \{ get; set; }

    public string Name \{ get; set; \} = string.Empty;
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DapperFluentMap\src\DapperFluentMapDemo\CustomerMap.cs" label="CustomerMap.cs" >

  This is the use of **DapperFluentMap** in *CustomerMap.cs*

```csharp showLineNumbers 
using Dapper.FluentMap.Mapping;

public sealed class CustomerMap : EntityMap<Customer>
{
    public CustomerMap()
    {
        Map(customer => customer.Id).ToColumn("customer_id");
        Map(customer => customer.Name).ToColumn("customer_name");
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DapperFluentMap\src\DapperFluentMapDemo\obj\GX\Dapper.FluentMap.Generators\Dapper.FluentMap.Generators.MappingRegistrationGenerator\DapperFluentMapGeneratedRegistration.g.cs" label="DapperFluentMapGeneratedRegistration.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
namespace Dapper.FluentMap
{
    [global::System.CodeDom.Compiler.GeneratedCode("Dapper.FluentMap.Generators", "2.0.0")]
    internal static class DapperFluentMapGeneratedRegistration
    {
        public static global::Dapper.FluentMap.Configuration.FluentMapConfiguration AddGeneratedMappings(
            this global::Dapper.FluentMap.Configuration.FluentMapConfiguration configuration)
        {
            if (configuration == null)
            {
                throw new global::System.ArgumentNullException(nameof(configuration));
            }

            return configuration
                .AddMap<global::CustomerMap>()
                .AddGeneratedMaterializer<global::Customer>(
                    new global::Dapper.FluentMap.Materialization.GeneratedMaterializerColumn[]
                    {
                        global::Dapper.FluentMap.Materialization.GeneratedMaterializerColumn.Map("customer_id", "Id"),
                        global::Dapper.FluentMap.Materialization.GeneratedMaterializerColumn.Map("customer_name", "Name")
                    },
                    global::Dapper.FluentMap.DapperFluentMapGeneratedMaterializers.Read0)
                ;
        }
    }

    [global::System.CodeDom.Compiler.GeneratedCode("Dapper.FluentMap.Generators", "2.0.0")]
    internal static class DapperFluentMapGeneratedMaterializers
    {

        internal static global::Customer Read0(global::System.Data.IDataRecord record)
        {
            if (record == null)
            {
                throw new global::System.ArgumentNullException(nameof(record));
            }

            var entity = new global::Customer();
            entity.Id = Read<int>(record, 0, "global::Customer", null, "Id", "customer_id", "int");
            entity.Name = Read<string>(record, 1, "global::Customer", null, "Name", "customer_name", "string");

            return entity;
        }

        private static T Read<T>(
            global::System.Data.IDataRecord record,
            int ordinal,
            string entityTypeName,
            string profileTypeName,
            string memberPath,
            string columnName,
            string targetTypeName)
        {
            if (record.IsDBNull(ordinal))
            {
                return default(T);
            }

            var value = record.GetValue(ordinal);
            try
            {
                return ConvertValue<T>(value);
            }
            catch (global::System.Exception exception) when (!(exception is global::Dapper.FluentMap.FluentMapConfigurationException))
            {
                var profileContext = profileTypeName == null
                    ? string.Empty
                    : " Profile: '" + profileTypeName + "'.";
                throw new global::Dapper.FluentMap.FluentMapConfigurationException(
                    "Generated materialization failed for entity '" + entityTypeName + "'." + profileContext +
                    " Member path: '" + memberPath + "'. Column: '" + columnName + "'. Provider CLR type: '" + value.GetType().FullName +
                    "'. Target type: '" + targetTypeName + "'. Generated materializers do not fall back to runtime reflection conversion.",
                    exception);
            }
        }

        private static TTarget ReadConverted<TDatabase, TProperty, TTarget>(
            global::System.Data.IDataRecord record,
            int ordinal,
            global::Dapper.FluentMap.Mapping.IReadPropertyConverter<TDatabase, TProperty> converter,
            string entityTypeName,
            string profileTypeName,
            string memberPath,
            string columnName,
            string converterTypeName,
            string converterDatabaseTypeName,
            string converterPropertyTypeName,
            string targetTypeName)
        {
            var value = record.GetValue(ordinal);
            if (value == null || value == global::System.DBNull.Value)
            {
                return default(TTarget);
            }

            try
            {
                var converted = converter.ConvertFromDatabase(ConvertValue<TDatabase>(value));
                if ((object)converted == null && (object)default(TTarget) != null)
                {
                    throw new global::System.InvalidOperationException(
                        "Read converter '" + converterTypeName + "' returned null for non-nullable target type '" + targetTypeName + "'.");
                }

                return (TTarget)(object)converted;
            }
            catch (global::System.Exception exception) when (!(exception is global::Dapper.FluentMap.FluentMapConfigurationException))
            {
                var profileContext = profileTypeName == null
                    ? string.Empty
                    : " Profile: '" + profileTypeName + "'.";
                throw new global::Dapper.FluentMap.FluentMapConfigurationException(
                    "Read converter failed for entity '" + entityTypeName + "'." + profileContext +
                    " Member path: '" + memberPath + "'. Column: '" + columnName + "'. Converter: '" + converterTypeName +
                    "'. Source type: '" + value.GetType().FullName + "'. Converter database type: '" + converterDatabaseTypeName +
                    "'. Converter property type: '" + converterPropertyTypeName + "'. Target type: '" + targetTypeName +
                    "'. See the inner exception for the converter failure.",
                    exception);
            }
        }

        private static T ConvertValue<T>(object value)
        {
            if (value is T typedValue)
            {
                return typedValue;
            }

            var targetType = typeof(T);
            var conversionType = global::System.Nullable.GetUnderlyingType(targetType) ?? targetType;
#if NET6_0_OR_GREATER
            if (conversionType == typeof(global::System.DateOnly) && value is global::System.DateTime dateTimeForDate)
            {
                return (T)(object)global::System.DateOnly.FromDateTime(dateTimeForDate);
            }

            if (conversionType == typeof(global::System.TimeOnly))
            {
                if (value is global::System.DateTime dateTimeForTime)
                {
                    return (T)(object)global::System.TimeOnly.FromDateTime(dateTimeForTime);
                }

                if (value is global::System.TimeSpan timeSpanForTime)
                {
                    return (T)(object)global::System.TimeOnly.FromTimeSpan(timeSpanForTime);
                }
            }

            if (conversionType == typeof(global::System.DateTime) && value is global::System.DateOnly dateOnly)
            {
                return (T)(object)dateOnly.ToDateTime(default(global::System.TimeOnly));
            }

            if (conversionType == typeof(global::System.TimeSpan) && value is global::System.TimeOnly timeOnly)
            {
                return (T)(object)timeOnly.ToTimeSpan();
            }
#endif

            if (conversionType.IsEnum)
            {
                var enumValue = value is string text
                    ? global::System.Enum.Parse(conversionType, text)
                    : global::System.Enum.ToObject(conversionType, value);
                return (T)enumValue;
            }

            if (conversionType == typeof(global::System.Guid) && value is string guidText)
            {
                return (T)(object)new global::System.Guid(guidText);
            }

            return (T)global::System.Convert.ChangeType(value, conversionType, global::System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project DapperFluentMap ](/sources/DapperFluentMap.zip)

:::


### Share DapperFluentMap 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap&quote=DapperFluentMap" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap&text=DapperFluentMap:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap&title=DapperFluentMap" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap&title=DapperFluentMap&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDapperFluentMap" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/DapperFluentMap

<SameCategory />

