---
sidebar_position: 3040
title: 304 - DotNetBrightener.Mapper
description: Compile-time DTO and projection mapping
slug: /DotNetBrightener.Mapper
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveMapper.mdx';

# DotNetBrightener.Mapper  by Vampire Coder


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/DotNetBrightener.Mapper?label=DotNetBrightener.Mapper)](https://www.nuget.org/packages/DotNetBrightener.Mapper/)
[![GitHub last commit](https://img.shields.io/github/last-commit/dotnetbrightener/dotnet-brightener-framework?label=updated)](https://github.com/dotnetbrightener/dotnet-brightener-framework)
![GitHub Repo stars](https://img.shields.io/github/stars/dotnetbrightener/dotnet-brightener-framework?style=social)

## Details

### Info
:::info

Name: **DotNetBrightener.Mapper**

DotNetBrightener.Mapper is a compile-time DTO and projection generator. It generates source constructors, LINQ projection expressions, and optional reverse mapping from a MappingTarget source type.


Author: Vampire Coder

NuGet: 
*https://www.nuget.org/packages/DotNetBrightener.Mapper/*   


You can find more details at https://github.com/dotnetbrightener/dotnet-brightener-framework

Source: https://github.com/dotnetbrightener/dotnet-brightener-framework

:::

### Author
:::note
Vampire Coder 
![Alt text](https://github.com/dotnetbrightener.png)
:::

## Original Readme
:::note

### DotNetBrightener.Mapper

DotNetBrightener.Mapper is a source generator for compile-time DTO and projection mapping in .NET.

The `MappingTarget<TSource>` attribute defines the target DTO from a source model. The generator creates mapped properties, a constructor that accepts the source type, and a `Projection` expression for LINQ and EF Core queries. Properties can be excluded from the generated target.

Package: https://www.nuget.org/packages/DotNetBrightener.Mapper/
Source: https://github.com/dotnetbrightener/dotnet-brightener-framework


:::

### About
:::note

Compile-time DTO and projection mapping


Generating source constructors and LINQ projection expressions


Excluding sensitive source properties from target DTOs


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **DotNetBrightener.Mapper**
```xml showLineNumbers {16}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="DotNetBrightener.Mapper" Version="2026.0.2" />
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DotNetBrightener.Mapper\src\MapperDemo\Program.cs" label="Program.cs" >

  This is the use of **DotNetBrightener.Mapper** in *Program.cs*

```csharp showLineNumbers 
using MapperDemo;

var person = new Person
{
    Id = 42,
    FirstName = "Andrei",
    LastName = "Ignat",
    Password = "secret"
};

var dto = new PersonDto(person);
Console.WriteLine($"{dto.Id}: {dto.FullName}");

var projected = new[] \{ person }
    .AsQueryable()
    .Select(PersonDto.Projection)
    .Single();
Console.WriteLine($"Projected: {projected.FullName}");

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DotNetBrightener.Mapper\src\MapperDemo\Person.cs" label="Person.cs" >

  This is the use of **DotNetBrightener.Mapper** in *Person.cs*

```csharp showLineNumbers 
namespace MapperDemo;

public class Person
{
    public int Id \{ get; set; }
    public string FirstName \{ get; set; \} = string.Empty;
    public string LastName \{ get; set; \} = string.Empty;
    public string Password \{ get; set; \} = string.Empty;
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DotNetBrightener.Mapper\src\MapperDemo\PersonDto.cs" label="PersonDto.cs" >

  This is the use of **DotNetBrightener.Mapper** in *PersonDto.cs*

```csharp showLineNumbers 
using DotNetBrightener.Mapper;

namespace MapperDemo;

[MappingTarget<Person>(nameof(Person.Password))]
public partial class PersonDto
{
    public string FullName => $"{FirstName} {LastName}";
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\DotNetBrightener.Mapper\src\MapperDemo\obj\GX\DotNetBrightener.Mapper\DotNetBrightener.Mapper.Generators.MappingTargetGenerators.TargetGenerator\MapperDemo.PersonDto.g.cs" label="MapperDemo.PersonDto.g.cs" >
```csharp showLineNumbers 
// <auto-generated>
//     This code was generated by the mapping target source generator v2026.0.2.0.
//     Changes to this file may cause incorrect behavior and will be lost if
//     the code is regenerated.
// </auto-generated>

using System;
using System.Linq;
using System.Linq.Expressions;

#nullable enable

namespace MapperDemo;
public partial class PersonDto
{
    public int Id \{ get; set; }
    public string FirstName \{ get; set; \} = string.Empty;
    public string LastName \{ get; set; \} = string.Empty;

    /// <summary>
    /// Initializes a new instance of the <see cref="PersonDto"/> class with default values.
    /// </summary>
    /// <remarks>
    /// This constructor is useful for unit testing, object initialization, and scenarios
    /// where you need to create an empty instance and populate properties later.
    /// </remarks>
    public PersonDto()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PersonDto"/> class from the specified <see cref="Person"/>.
    /// </summary>
    /// <param name="source">The source <see cref="Person"/> object to copy data from.</param>
    public PersonDto(global::MapperDemo.Person source) : this(source, 0, new System.Collections.Generic.HashSet<object>(System.Collections.Generic.ReferenceEqualityComparer.Instance))
    {
    }

    /// <summary>
    /// Constructor with depth tracking to prevent stack overflow from circular references.
    /// </summary>
    /// <param name="source">The source object to copy data from.</param>
    /// <param name="__depth">Current nesting depth for circular reference detection.</param>
    /// <param name="__processed">Set of already processed objects to detect circular references.</param>
    /// <remarks>
    /// This constructor is public to support nested targets across different assemblies.
    /// For typical usage, prefer the single-parameter constructor or FromSource factory method.
    /// </remarks>
    public PersonDto(global::MapperDemo.Person source, int __depth, System.Collections.Generic.HashSet<object>? __processed)
    {
        this.Id = source.Id;
        this.FirstName = source.FirstName;
        this.LastName = source.LastName;
    }

    /// <summary>
    /// Creates a new instance of <see cref="PersonDto"/> from the specified <see cref="Person"/>.
    /// </summary>
    /// <param name="source">The source <see cref="Person"/> object to copy data from.</param>
    /// <returns>A new <see cref="PersonDto"/> instance with all properties initialized from the source.</returns>
    /// <remarks>
    /// This static factory method provides optimal performance for runtime mapping by allowing
    /// direct delegate creation instead of expression compilation.
    /// </remarks>
    public static PersonDto FromSource(global::MapperDemo.Person source)
    {
        return new PersonDto(source, 0, new System.Collections.Generic.HashSet<object>(System.Collections.Generic.ReferenceEqualityComparer.Instance));
    }

    /// <summary>
    /// Gets the projection expression for converting <see cref="Person"/> to <see cref="PersonDto"/>.
    /// Use this for LINQ and Entity Framework query projections.
    /// </summary>
    /// <value>An expression tree that can be used in LINQ queries for efficient database projections.</value>
    /// <example>
    /// <code>
    /// var dtos = context.Persons
    ///     .Where(x => x.IsActive)
    ///     .Select(PersonDto.Projection)
    ///     .ToList();
    /// </code>
    /// </example>
    public static Expression<Func<global::MapperDemo.Person, PersonDto>> Projection =>
        source => new PersonDto
        {
            Id = source.Id,
            FirstName = source.FirstName,
            LastName = source.LastName
        };
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project DotNetBrightener.Mapper ](/sources/DotNetBrightener.Mapper.zip)

:::


### Share DotNetBrightener.Mapper 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper&quote=DotNetBrightener.Mapper" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper&text=DotNetBrightener.Mapper:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper&title=DotNetBrightener.Mapper" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper&title=DotNetBrightener.Mapper&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDotNetBrightener.Mapper" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/DotNetBrightener.Mapper

<SameCategory />

