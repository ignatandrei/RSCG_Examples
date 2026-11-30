---
sidebar_position: 3130
title: 313 - Hardcoded.NET
description: Generating compile-time SQL string constants from .sql files
slug: /Hardcoded.NET
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveFilesToCode.mdx';

# Hardcoded.NET  by Emanuele Onnivello


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/Hardcoded.NET?label=Hardcoded.NET)](https://www.nuget.org/packages/Hardcoded.NET/)
[![GitHub last commit](https://img.shields.io/codeberg.org/last-commit/wave/Hardcoded.NET?label=updated)](https://codeberg.org/wave/Hardcoded.NET)
![GitHub Repo stars](https://img.shields.io/codeberg.org/stars/wave/Hardcoded.NET?style=social)

## Details

### Info
:::info

Name: **Hardcoded.NET**

Turn 'hardcoding' into a performance feature. Ironic, but accurate. It is a source generator that leverages Roslyn to convert resources into mapped constants.

Author: Emanuele Onnivello

NuGet: 
*https://www.nuget.org/packages/Hardcoded.NET/*   


You can find more details at https://codeberg.org/wave/Hardcoded.NET

Source: https://codeberg.org/wave/Hardcoded.NET

:::

### Author
:::note
Emanuele Onnivello 
![Alt text](https://codeberg.org/wave.png)
:::

## Original Readme
:::note



:::

### About
:::note

Generating compile-time SQL string constants from .sql files


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **Hardcoded.NET**
```xml showLineNumbers {11}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Hardcoded.NET" Version="0.2.1">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
    <AdditionalFiles Include="PersonQueries.sql" />
  </ItemGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Hardcoded.NET\src\HardcodedDemo\Program.cs" label="Program.cs" >

  This is the use of **Hardcoded.NET** in *Program.cs*

```csharp showLineNumbers 
using HardcodedDemo;

Console.WriteLine(PersonQueries.GetPersonById);

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Hardcoded.NET\src\HardcodedDemo\PersonQueries.sql" label="PersonQueries.sql" >

  This is the use of **Hardcoded.NET** in *PersonQueries.sql*

```csharp showLineNumbers 
-- @hardcoded
-- @namespace HardcodedDemo
-- @class PersonQueries
-- @query GetPersonById
-- Retrieves a person by identifier
SELECT Id, Name
FROM Person
WHERE Id = @Id

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Hardcoded.NET\src\HardcodedDemo\obj\GX\Hardcoded.NET\Hardcoded.NET.Hardcoded\HardcodedDemo.PersonQueries.g.cs" label="HardcodedDemo.PersonQueries.g.cs" >
```csharp showLineNumbers 
namespace HardcodedDemo;

internal static partial class PersonQueries
{
    /// <summary>
    /// Retrieves a person by identifier
    /// </summary>
    internal const string GetPersonById = @"SELECT Id, Name
FROM Person
WHERE Id = @Id";

}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project Hardcoded.NET ](/sources/Hardcoded.NET.zip)

:::


### Share Hardcoded.NET 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET&quote=Hardcoded.NET" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET&text=Hardcoded.NET:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET&title=Hardcoded.NET" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET&title=Hardcoded.NET&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FHardcoded.NET" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/Hardcoded.NET

<SameCategory />

