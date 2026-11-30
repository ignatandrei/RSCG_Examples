---
sidebar_position: 3100
title: 310 - Splice
description: Intercept method calls at compile time using C# 14 interceptors
slug: /Splice
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveAOP.mdx';

# Splice  by Tyrrx


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/Splice?label=Splice)](https://www.nuget.org/packages/Splice/)
[![GitHub last commit](https://img.shields.io/github/last-commit/Tyrrx/Splice?label=updated)](https://github.com/Tyrrx/Splice)
![GitHub Repo stars](https://img.shields.io/github/stars/Tyrrx/Splice?style=social)

## Details

### Info
:::info

Name: **Splice**

A C# .NET library for Roslyn Source Generators implementing C# 14 Interceptors.

Author: Tyrrx

NuGet: 
*https://www.nuget.org/packages/Splice/*   


You can find more details at https://github.com/Tyrrx/Splice

Source: https://github.com/Tyrrx/Splice

:::

### Author
:::note
Tyrrx 
![Alt text](https://github.com/Tyrrx.png)
:::

## Original Readme
:::note

### Splice 🧬

![GitHub License](https://img.shields.io/github/license/Tyrrx/Splice)
![GitHub Release](https://img.shields.io/github/v/release/Tyrrx/Splice)
![GitHub Actions Workflow Status](https://img.shields.io/github/actions/workflow/status/Tyrrx/Splice/ci.yml)

A C# .NET solution focused on Roslyn Source Generators, specifically implementing C# 14 "Interceptors". This framework allows you to easily intercept and replace method calls at compile time.

###### Quick Start 🏁

######### 1. Installation 📦

Get Splice from NuGet: [Splice](https://www.nuget.org/packages/Splice).

Add the `Splice` as a source generator to your project. If you are using NuGet:

```sh
dotnet add package Splice
```

Or via the `.csproj`:

```xml
<PackageReference Include="Splice" Version="0.0.1">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
</PackageReference>
```

######### 2. Project Configuration ⚙️

Interceptors are a C# 11+ feature (fully matured in C# 14). You need to enable them in your `.csproj` (C# 12+ required for basic support, C# 14 for full stability):

```xml
<PropertyGroup>
  <!-- Required: Interceptors are a preview/new feature (C# 14.0 or preview) -->
  <LangVersion>preview</LangVersion>
  
  <!-- Required: You must explicitly allow namespaces to contain interceptors -->
  <InterceptorsNamespaces>$(InterceptorsNamespaces);MyProject.Interceptors</InterceptorsNamespaces>
  
  <!-- Optional: Useful for debugging generated code -->
  <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
</PropertyGroup>
```

---

###### How to Use 🛠️

######### Create an Interceptor

To intercept a method, create a **partial class** and a **partial method** decorated with the `[Interceptor]` attribute.

```csharp
using System;
using Generators; // Namespace for the [Interceptor] attribute

namespace MyProject.Interceptors;

public static partial class MyInterceptor
{
    // Intercept Console.WriteLine(string) calls
    [Interceptor(typeof(Console), nameof(Console.WriteLine))]
    public static partial void WriteLine(string? message)
    {
        // NOTE: Calls to the intercepted method within its OWN body are NOT intercepted.
        // However, if this method calls ANOTHER method that then calls Console.WriteLine,
        // ⚠️ you might run into infinite recursion!
        Console.WriteLine($"[Intercepted] {message}");
    }
}
```

######### Attribute Variations

The framework provides two ways to specify the target method:

<details>
<summary><b>1. Type-based (Recommended for non-generic targets)</b></summary>

```csharp
[Interceptor(typeof(TargetType), "MethodName")]
```
</details>

<details>
<summary><b>2. Generic-based (Clean syntax)</b></summary>

```csharp
[Interceptor<TargetType>("MethodName")]
```
</details>

---

###### Configuration Details ⚙️

######### The `InterceptorsNamespaces` Property

The C# compiler requires you to explicitly list the namespaces that are allowed to contain interceptors for security and performance reasons. 

If your interceptor is in `MyProject.Interceptors`, you **must** add that namespace to the `<InterceptorsNamespaces>` property in your `.csproj`. You can add multiple namespaces separated by semicolons.

```xml
<InterceptorsNamespaces>$(InterceptorsNamespaces);Namespace1;Namespace2</InterceptorsNamespaces>
```

---

###### Features ✨
- **Core Interceptor Source Generator**: Automatically maps interceptors to their call sites.
- **Recursion Protection**: Prevents an interceptor from intercepting itself (only within its own method body).
- **Sample project**: Real-world demonstration of interception.
- **Comprehensive test suite**: Using xUnit v3 to ensure stability.

###### Automated Workflows 🤖

######### Continuous Integration (CI)
The project uses GitHub Actions to automatically build and test every push and pull request targeting the `main` branch.

######### Continuous Deployment (CD)
Releases are automated via GitHub Actions. Pushing a tag matching `v*` (e.g., `v1.0.0`) triggers:
1. Automated build and test.
2. Creation of a GitHub Release with build artifacts.
3. Publishing the package to NuGet.org.

**Note**: To publish to NuGet, a `NUGET_API_KEY` must be configured in the repository's GitHub Secrets.



:::

### About
:::note

Intercept method calls at compile time using C# 14 interceptors


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **Splice**
```xml showLineNumbers {11}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <LangVersion>preview</LangVersion>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
    <InterceptorsNamespaces>$(InterceptorsNamespaces);SpliceDemo</InterceptorsNamespaces>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Splice" Version="0.0.2">
      <PrivateAssets>all</PrivateAssets>
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Splice\src\SpliceDemo\Program.cs" label="Program.cs" >

  This is the use of **Splice** in *Program.cs*

```csharp showLineNumbers 
using SpliceDemo;

var person = new Person
{
    FirstName = "Ignat",
    LastName = "Andrei"
};

Console.WriteLine(person.FullName());

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Splice\src\SpliceDemo\Person.cs" label="Person.cs" >

  This is the use of **Splice** in *Person.cs*

```csharp showLineNumbers 
namespace SpliceDemo;

public class Person
{
    public string FirstName \{ get; set; \} = string.Empty;
    public string LastName \{ get; set; \} = string.Empty;

    public string FullName()
    {
        return $"{FirstName} {LastName}";
    }
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Splice\src\SpliceDemo\PersonInterceptors.cs" label="PersonInterceptors.cs" >

  This is the use of **Splice** in *PersonInterceptors.cs*

```csharp showLineNumbers 
using Splice;

namespace SpliceDemo;

public static partial class PersonInterceptors
{
    [Interceptor(typeof(Person), nameof(Person.FullName))]
    public static partial string InterceptFullName(this Person person)
    {
        return $"Intercepted: {person.FirstName} {person.LastName}";
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Splice\src\SpliceDemo\obj\GX\Splice\Splice.InterceptorSourceGenerator\InterceptorAttribute.g.cs" label="InterceptorAttribute.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
namespace Splice
{
    [System.AttributeUsage(System.AttributeTargets.Method)]
    public class InterceptorAttribute<T> : System.Attribute
    {
        public string Value \{ get; }
        public InterceptorAttribute(string value) => Value = value;
    }
    
    [System.AttributeUsage(System.AttributeTargets.Method)]
    public class InterceptorAttribute : System.Attribute
    {
        public string Value \{ get; }
        public InterceptorAttribute(System.Type type, string methodName) => Value = methodName;
    }
}
namespace System.Runtime.CompilerServices
{
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class InterceptsLocationAttribute : Attribute
    {
        public InterceptsLocationAttribute(int version, string data) {}
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Splice\src\SpliceDemo\obj\GX\Splice\Splice.InterceptorSourceGenerator\SpliceDemo.PersonInterceptors.InterceptFullName.g.cs" label="SpliceDemo.PersonInterceptors.InterceptFullName.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable
using System.Runtime.CompilerServices;
namespace SpliceDemo;
public partial class PersonInterceptors
{
    [InterceptsLocation(version: 1, data: "9DKI4o9W3a8ZSE3JDek9koMAAABQcm9ncmFtLmNz")]
    public static partial string InterceptFullName(this Person person);
}
```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project Splice ](/sources/Splice.zip)

:::


### Share Splice 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice&quote=Splice" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice&text=Splice:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice&title=Splice" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice&title=Splice&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSplice" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/Splice

<SameCategory />

