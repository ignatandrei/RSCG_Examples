---
sidebar_position: 3000
title: 300 - Zomp.MethodCloning.Variants
description: Generate format, type, or mode variants from one written method.
slug: /Zomp.MethodCloning.Variants
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveTemplating.mdx';

# Zomp.MethodCloning.Variants  by Zomp Inc.


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/Zomp.MethodCloning.Variants?label=Zomp.MethodCloning.Variants)](https://www.nuget.org/packages/Zomp.MethodCloning.Variants/)
[![GitHub last commit](https://img.shields.io/github/last-commit/zompinc/method-cloning?label=updated)](https://github.com/zompinc/method-cloning)
![GitHub Repo stars](https://img.shields.io/github/stars/zompinc/method-cloning?style=social)

## Details

### Info
:::info

Name: **Zomp.MethodCloning.Variants**

A source generator which writes the variants of a method from the one written by hand: SaveAsBmp becomes SaveAsGif and SaveAsPng, with their types and documentation. Replaces T4 templates which stamp out the same method once per type.

Author: Zomp Inc.

NuGet: 
*https://www.nuget.org/packages/Zomp.MethodCloning.Variants/*   


You can find more details at https://github.com/zompinc/method-cloning

Source: https://github.com/zompinc/method-cloning

:::

### Author
:::note
Zomp Inc. 
![Alt text](https://github.com/zompinc.png)
:::

## Original Readme
:::note

### Zomp.MethodCloning

**Roslyn source generators that copy methods, so you write each one once.**

| I want to...                                                          | Use                                                            |
| --------------------------------------------------------------------- | -------------------------------------------------------------- |
| Stop maintaining T4 templates that repeat a method per format or type | [Zomp.MethodCloning.Variants](https://github.com/zompinc/method-cloning/src/Zomp.MethodCloning.Variants) |
| Write my own generator that copies methods and changes them           | [Zomp.MethodCloning](https://github.com/zompinc/method-cloning/src/Zomp.MethodCloning)                   |

[Zomp.SyncMethodGenerator](https://github.com/zompinc/sync-method-generator), which writes the sync version of async methods, is built on the same core.

###### Learn more

- [Variants reference](https://github.com/zompinc/method-cloning/docs/variants.md): every rule, the limitations, and migrating from T4.
- [AGENTS.md](https://github.com/zompinc/method-cloning/AGENTS.md): how the repository is built and tested, and the rules the core's source files follow.

###### Build

```bash
dotnet build
dotnet test
```


:::

### About
:::note

Generate format, type, or mode variants from one written method.


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **Zomp.MethodCloning.Variants**
```xml showLineNumbers {11}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Zomp.MethodCloning.Variants" Version="1.0.24">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>
  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\Program.cs" label="Program.cs" >

  This is the use of **Zomp.MethodCloning.Variants** in *Program.cs*

```csharp showLineNumbers 
using MethodCloningDemo;
using MethodCloningDemo.Formats.Bmp;
using MethodCloningDemo.Formats.Gif;
using MethodCloningDemo.Formats.Png;

var image = new Image();

ImageExtensions.SaveAsBmp(image, new BmpEncoder());
ImageExtensions.SaveAsGif(image, new GifEncoder());
ImageExtensions.SaveAsPng(image, new PngEncoder());

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\ImageExtensions.cs" label="ImageExtensions.cs" >

  This is the use of **Zomp.MethodCloning.Variants** in *ImageExtensions.cs*

```csharp showLineNumbers 
using MethodCloningDemo.Formats.Bmp;
using Zomp.MethodCloning;

namespace MethodCloningDemo;

public class Image
{
}

public static partial class ImageExtensions
{
    /// <summary>Saves the image in the Bmp format.</summary>
    [CloneVariants("Bmp", "Gif", "Png")]
    public static void SaveAsBmp(Image image, BmpEncoder encoder)
    {
        Console.WriteLine($"Saving {BmpFormat.Instance.Name}: {encoder.Name}");
    }
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\Formats.cs" label="Formats.cs" >

  This is the use of **Zomp.MethodCloning.Variants** in *Formats.cs*

```csharp showLineNumbers 
namespace MethodCloningDemo.Formats.Bmp
{
    public sealed class BmpEncoder
    {
        public string Name => "BMP encoder";
    }

    public sealed class BmpFormat
    {
        public static BmpFormat Instance \{ get; \} = new();
        public string Name => "BMP";
    }
}

namespace MethodCloningDemo.Formats.Gif
{
    public sealed class GifEncoder
    {
        public string Name => "GIF encoder";
    }

    public sealed class GifFormat
    {
        public static GifFormat Instance \{ get; \} = new();
        public string Name => "GIF";
    }
}

namespace MethodCloningDemo.Formats.Png
{
    public sealed class PngEncoder
    {
        public string Name => "PNG encoder";
    }

    public sealed class PngFormat
    {
        public static PngFormat Instance \{ get; \} = new();
        public string Name => "PNG";
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\obj\GX\Zomp.MethodCloning.Variants\Zomp.MethodCloning.Variants.VariantGenerator\CloneVariantsAttribute.g.cs" label="CloneVariantsAttribute.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
namespace Zomp.MethodCloning
{
    /// <summary>
    /// Writes variants of a method from the one written by hand. The word naming the variant the
    /// method was written for is swapped for each of the others: in the name of the method, in the
    /// types and static members it refers to, and in its documentation.
    /// </summary>
    /// <remarks>
    /// Applied to a partial type, it marks every method in the same declaration of the type.
    /// </remarks>
    [global::System.AttributeUsage(
        global::System.AttributeTargets.Method |
        global::System.AttributeTargets.Class |
        global::System.AttributeTargets.Struct |
        global::System.AttributeTargets.Interface,
        AllowMultiple = false,
        Inherited = false)]
    [global::System.Diagnostics.Conditional("ZOMP_METHOD_CLONING_ATTRIBUTES")]
    internal sealed class CloneVariantsAttribute : global::System.Attribute
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="CloneVariantsAttribute"/> class.
        /// </summary>
        /// <param name="original">The word naming the variant the method is written for, such as <c>Bmp</c>.</param>
        /// <param name="variants">The words naming the variants to write, such as <c>Gif</c> and <c>Png</c>.</param>
        public CloneVariantsAttribute(string original, params string[] variants)
        {
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\obj\GX\Zomp.MethodCloning.Variants\Zomp.MethodCloning.Variants.VariantGenerator\MethodCloningDemo.ImageExtensions.SaveAsBmp.Gif.g.cs" label="MethodCloningDemo.ImageExtensions.SaveAsBmp.Gif.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable

using MethodCloningDemo.Formats.Gif;
using Zomp.MethodCloning;

namespace MethodCloningDemo;
public static partial class ImageExtensions
{
    /// <summary>Saves the image in the Gif format.</summary>
    public static void SaveAsGif(global::MethodCloningDemo.Image image, global::MethodCloningDemo.Formats.Gif.GifEncoder encoder)
    {
        global::System.Console.WriteLine($"Saving {(global::MethodCloningDemo.Formats.Gif.GifFormat.Instance.Name)}: {(encoder.Name)}");
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Zomp.MethodCloning.Variants\src\MethodCloningDemo\obj\GX\Zomp.MethodCloning.Variants\Zomp.MethodCloning.Variants.VariantGenerator\MethodCloningDemo.ImageExtensions.SaveAsBmp.Png.g.cs" label="MethodCloningDemo.ImageExtensions.SaveAsBmp.Png.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable

using MethodCloningDemo.Formats.Png;
using Zomp.MethodCloning;

namespace MethodCloningDemo;
public static partial class ImageExtensions
{
    /// <summary>Saves the image in the Png format.</summary>
    public static void SaveAsPng(global::MethodCloningDemo.Image image, global::MethodCloningDemo.Formats.Png.PngEncoder encoder)
    {
        global::System.Console.WriteLine($"Saving {(global::MethodCloningDemo.Formats.Png.PngFormat.Instance.Name)}: {(encoder.Name)}");
    }
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project Zomp.MethodCloning.Variants ](/sources/Zomp.MethodCloning.Variants.zip)

:::


### Share Zomp.MethodCloning.Variants 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants&quote=Zomp.MethodCloning.Variants" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants&text=Zomp.MethodCloning.Variants:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants&title=Zomp.MethodCloning.Variants" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants&title=Zomp.MethodCloning.Variants&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FZomp.MethodCloning.Variants" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/Zomp.MethodCloning.Variants

<SameCategory />

