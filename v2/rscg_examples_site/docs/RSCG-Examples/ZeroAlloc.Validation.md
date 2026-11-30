---
sidebar_position: 3110
title: 311 - ZeroAlloc.Validation
description: Generating attribute-based validators without reflection
slug: /ZeroAlloc.Validation
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveValidator.mdx';

# ZeroAlloc.Validation  by Marcel Roozekrans


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/ZeroAlloc.Validation?label=ZeroAlloc.Validation)](https://www.nuget.org/packages/ZeroAlloc.Validation/)
[![GitHub last commit](https://img.shields.io/github/last-commit/ZeroAlloc-Net/ZeroAlloc.Validation?label=updated)](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation)
![GitHub Repo stars](https://img.shields.io/github/stars/ZeroAlloc-Net/ZeroAlloc.Validation?style=social)

## Details

### Info
:::info

Name: **ZeroAlloc.Validation**

Package Description

Author: Marcel Roozekrans

NuGet: 
*https://www.nuget.org/packages/ZeroAlloc.Validation/*   


You can find more details at https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation

Source: https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation

:::

### Author
:::note
Marcel Roozekrans 
![Alt text](https://github.com/ZeroAlloc-Net.png)
:::

## Original Readme
:::note

### ZeroAlloc.Validation

[![NuGet](https://img.shields.io/nuget/v/ZeroAlloc.Validation.svg)](https://www.nuget.org/packages/ZeroAlloc.Validation)
[![Build](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/actions/workflows/ci.yml/badge.svg)](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/actions/workflows/ci.yml)
[![codecov](https://codecov.io/gh/ZeroAlloc-Net/ZeroAlloc.Validation/graph/badge.svg)](https://codecov.io/gh/ZeroAlloc-Net/ZeroAlloc.Validation)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/LICENSE)
[![AOT](https://img.shields.io/badge/AOT--Compatible-passing-brightgreen)](https://learn.microsoft.com/dotnet/core/deploying/native-aot/)
[![GitHub Sponsors](https://img.shields.io/github/sponsors/MarcelRoozekrans?style=flat&logo=githubsponsors&color=ea4aaa&label=Sponsor)](https://github.com/sponsors/MarcelRoozekrans)

Source-generated, attribute-based alternative to FluentValidation for .NET: no reflection, 0 bytes allocated when a model is valid, and NativeAOT-ready.

###### Why ZeroAlloc.Validation

- **Nothing allocated on the valid path.** A passing validation allocates 0 B, asserted by allocation regression tests for flat, nested and collection models. FluentValidation 12 allocates 696–3,528 B for the same models.
- **22.7–145.0× faster than FluentValidation 12** on the valid path, measured side by side in the same BenchmarkDotNet run.
- **Works under NativeAOT and trimming.** The validator is plain generated C#, with no reflection or expression trees; CI publishes and runs a NativeAOT sample on every build.
- **Mistakes surface at compile time.** A numeric rule on a string, an `[IsInEnum]` on a non-enum or a
  `[CustomValidation]` method with the wrong signature fails the build, not a request.

###### Install

```bash
dotnet add package ZeroAlloc.Validation
```

The source generator ships inside this package; nothing else is required.

The runtime packages target .NET 10 and .NET 11.

###### Quick start

```csharp
using System;
using ZeroAlloc.Validation;

var validator = new CreateOrderRequestValidator(); // generated at build time
var result = validator.Validate(new CreateOrderRequest \{ Reference = "", Amount = 0, Email = "nope" });

if (!result.IsValid)
    foreach (ref readonly var f in result.Failures)
        Console.WriteLine($"{f.PropertyName}: {f.ErrorMessage}");

[Validate]
public class CreateOrderRequest
{
    [NotEmpty, MaxLength(50)] public string  Reference \{ get; set; \} = "";
    [GreaterThan(0)]          public decimal Amount    \{ get; set; }
    [NotEmpty, EmailAddress]  public string  Email     \{ get; set; \} = "";
}
```

Mark a model with `[Validate]` and the generator writes `CreateOrderRequestValidator` for you. Running it prints:

```text
Reference: Reference must not be empty.
Amount: Amount must be greater than 0.
Email: Email must be a valid email address.
```

###### What you get

- 20 built-in rules as attributes: emptiness, equality, ranges, lengths, regex, e-mail, enums, precision and scale.
- Your own rules through reusable attributes, inline `[Must]` predicates or `[CustomValidation]` methods.
- Asynchronous rules, awaited by the generated `ValidateAsync`.
- Nested objects and collections, with property paths such as `Items[0].Sku` in the failures.
- Rules inherited from base types, conditional rules with `When`, `Unless` and `[SkipWhen]`, and short-circuiting with `[StopOnFirstFailure]`.
- Per-rule severity, `Error`, `Warning` or `Info`, and custom error messages with placeholders.
- Pipeline behaviors that wrap validation calls, without a per-call allocation.

Optional packages:

- [`ZeroAlloc.Validation.AspNetCore`](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/aspnetcore.md): validates request models automatically and returns HTTP 422 on failure.
- [`ZeroAlloc.Validation.Inject`](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/inject.md): registers every validator in DI with one `AddZeroAllocValidators()` call.
- [`ZeroAlloc.Validation.Options`](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/options.md): validates `Microsoft.Extensions.Options` at startup with `ValidateWithZeroAlloc()`.
- [`ZeroAlloc.Validation.Testing`](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/testing.md): fluent assertions for unit-testing validators.

###### Performance

| Scenario | Speedup vs FluentValidation 12 | Allocated (valid) |
|---|---:|---:|
| Flat model | 22.7× | 0 B vs 664 B |
| Nested model | 100.3× | 0 B vs 1,488 B |
| Collection, 3 items | 145.0× | 0 B vs 3,528 B |

Valid path, FluentValidation 12.2.0, measured 2026-10-21. Allocations are exact. Speed is shown as same-run ratios; absolute timings are not published. On the invalid path ZeroAlloc is 20.9–129.0× faster and allocates 13.0–77.5× less. See [Performance](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/performance.md) for the full results.

###### Learn more

- **Documentation:** [validation.zeroalloc.net](https://validation.zeroalloc.net), including the [attribute reference](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/attributes.md) and the [diagnostics list](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/diagnostics.md).
- **Upgrading from v1:** [Migrating to v2](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/docs/migrating-to-v2.md) and the [changelog](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/CHANGELOG.md).

Related ZeroAlloc packages:

- [ZeroAlloc.Mediator](https://github.com/ZeroAlloc-Net/ZeroAlloc.Mediator) ([docs](https://mediator.zeroalloc.net)): its `ZeroAlloc.Mediator.Validation` package runs these validators on every request before the handler.
- [ZeroAlloc.Results](https://github.com/ZeroAlloc-Net/ZeroAlloc.Results) ([docs](https://results.zeroalloc.net)): a Mediator request that returns `Result<T, ValidationError>` gets a failed validation back as a failure result, not an exception.
- [ZeroAlloc.Pipeline](https://github.com/ZeroAlloc-Net/ZeroAlloc.Pipeline) ([docs](https://pipeline.zeroalloc.net)): the pipeline-behavior model this library's validator behaviors are built on.
- [ZeroAlloc.Authorization](https://github.com/ZeroAlloc-Net/ZeroAlloc.Authorization) ([docs](https://authorization.zeroalloc.net)): plugs into the same Mediator pipeline and runs before validation, so a denied caller sees no validation errors.

Contributions are welcome: open an [issue](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/issues) or a pull request. Licensed under [MIT](https://github.com/ZeroAlloc-Net/ZeroAlloc.Validation/blob/main/LICENSE).


:::

### About
:::note

Generating attribute-based validators without reflection


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **ZeroAlloc.Validation**
```xml showLineNumbers {13}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="ZeroAlloc.Validation" Version="3.0.1" />
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\ZeroAlloc.Validation\src\ZeroAllocValidationDemo\Person.cs" label="Person.cs" >

  This is the use of **ZeroAlloc.Validation** in *Person.cs*

```csharp showLineNumbers 
using ZeroAlloc.Validation;

[Validate]
public class Person
{
    [NotEmpty, MaxLength(50)]
    public string FirstName \{ get; set; \} = "";

    [NotEmpty, MaxLength(50)]
    public string LastName \{ get; set; \} = "";
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\ZeroAlloc.Validation\src\ZeroAllocValidationDemo\Program.cs" label="Program.cs" >

  This is the use of **ZeroAlloc.Validation** in *Program.cs*

```csharp showLineNumbers 
var validator = new PersonValidator();

var person = new Person \{ FirstName = "Ignat", LastName = "Andrei" };
var result = validator.Validate(person);
Console.WriteLine($"{person.FirstName} {person.LastName} is valid: {result.IsValid}");

var invalidPerson = new Person \{ FirstName = "", LastName = "" };
var invalidResult = validator.Validate(invalidPerson);
Console.WriteLine($"Empty names are valid: {invalidResult.IsValid}");
foreach (ref readonly var failure in invalidResult.Failures)
{
    Console.WriteLine($"{failure.PropertyName}: {failure.ErrorMessage}");
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\ZeroAlloc.Validation\src\ZeroAllocValidationDemo\obj\GX\ZeroAlloc.Validation.Generator\ZeroAlloc.Validation.Generator.ValidatorGenerator\PersonValidator.g.cs" label="PersonValidator.g.cs" >
```csharp showLineNumbers 
// <auto-generated />
#nullable enable

using ZeroAlloc.Validation;

/// <summary>Validates <c>Person</c> instances against the rules declared on the type.</summary>
public sealed partial class PersonValidator : ValidatorFor<global::Person>
{
    /// <inheritdoc/>
    public override global::ZeroAlloc.Validation.ValidationResult Validate(global::Person instance)
    {
        var _buf = new global::ZeroAlloc.Validation.Internal.FailureBuffer(4);

        if (string.IsNullOrEmpty(instance.FirstName))
        {
            _buf.Add(new global::ZeroAlloc.Validation.ValidationFailure \{ PropertyName = "FirstName", ErrorMessage = "FirstName must not be empty." });
        }
        if (instance.FirstName is not null && (instance.FirstName.Length > 50))
        {
            _buf.Add(new global::ZeroAlloc.Validation.ValidationFailure \{ PropertyName = "FirstName", ErrorMessage = "FirstName must not exceed 50 characters." });
        }

        if (string.IsNullOrEmpty(instance.LastName))
        {
            _buf.Add(new global::ZeroAlloc.Validation.ValidationFailure \{ PropertyName = "LastName", ErrorMessage = "LastName must not be empty." });
        }
        if (instance.LastName is not null && (instance.LastName.Length > 50))
        {
            _buf.Add(new global::ZeroAlloc.Validation.ValidationFailure \{ PropertyName = "LastName", ErrorMessage = "LastName must not exceed 50 characters." });
        }

        return _buf.ToResult();
    }
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project ZeroAlloc.Validation ](/sources/ZeroAlloc.Validation.zip)

:::


### Share ZeroAlloc.Validation 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation&quote=ZeroAlloc.Validation" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation&text=ZeroAlloc.Validation:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation&title=ZeroAlloc.Validation" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation&title=ZeroAlloc.Validation&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZeroAlloc.Validation" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/ZeroAlloc.Validation

<SameCategory />

