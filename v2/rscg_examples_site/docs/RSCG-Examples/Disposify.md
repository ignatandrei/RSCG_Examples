---
sidebar_position: 3010
title: 301 - Disposify
description: Subscribing and unsubscribing C# events with the using-dispose pattern
slug: /Disposify
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveDisposer.mdx';

# Disposify  by ruccho


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/Disposify?label=Disposify)](https://www.nuget.org/packages/Disposify/)
[![GitHub last commit](https://img.shields.io/github/last-commit/ruccho/Disposify?label=updated)](https://github.com/ruccho/Disposify)
![GitHub Repo stars](https://img.shields.io/github/stars/ruccho/Disposify?style=social)

## Details

### Info
:::info

Name: **Disposify**

Disposify is a source generator to subscribe / unsubscribe C# events with using-IDisposable
            pattern.

Author: ruccho

NuGet: 
*https://www.nuget.org/packages/Disposify/*   


You can find more details at https://github.com/ruccho/Disposify

Source: https://github.com/ruccho/Disposify

:::

### Author
:::note
ruccho 
![Alt text](https://github.com/ruccho.png)
:::

## Original Readme
:::note

### Disposify

> [!WARNING]
> Currently very experimental.

Disposify is a source generator to subscribe / unsubscribe C# events with using-dispose pattern.

```csharp
using System;
using Disposify;

var c = new C();

using (c.Disposify().SomeEvent(v => ++v)) // subscribe with lambda
{
    c.Invoke(100);

} // unsubscribe on Dispose()

public class C
{
    public event Func<int, int>? SomeEvent;
    public int Invoke(int a) => SomeEvent.Invoke(a);
}
```

It is also useful to convert callbacks into `await` pattern.

```csharp
using System;
using System.Threading.Tasks;
using Disposify;

var c = new C();
var tcs = new TaskCompletionSource<int>();

using (c.Disposify().SomethingCompleted(result => tcs.TrySetResult(result)))
{
    var result = await tcs.Task;
}

public class C
{
    public event Action<int>? SomethingCompleted;
}
```

###### Installation

######### NuGet

Install from https://www.nuget.org/packages/Disposify/ .

######### Unity

Unity 2022.3.12f1 and later is supported.

Add a git dependency to package manager:

```
https://github.com/ruccho/Disposify.git?path=/Disposify.Unity/Packages/com.ruccho.disposify
```

###### Features

 - Disposifying events declared in non-generic classes

######### Not supported yet

 - Disposifying events declared in generic types and value types


###### Performance

 - Returned `IDisposable`s are automatically pooled after the disposal.
 - `Disposify()` seems to return `dynamic` but is replaced by performant overload (no dynamic, no boxed) by the source generator.

###### Usages

######### Disposifying static events

For **instance** types, use `((T)null).Disposify()`.

```csharp
using System;
using Disposify;

using (((C)null).Disposify().SomeEvent(v => ++v))
{
    C.Invoke(100);
}

public class C
{
    public static event Func<int, int>? SomeEvent;
    public static int Invoke(int a) => SomeEvent.Invoke(a);
}
```

For **static** types, use `[GenerateDisposifier(typeof(T))]`.

```csharp
using System;
using Disposify;

using (C_Disposifier.SomeEvent(v => ++v))
{
    C.Invoke(100);
}

public static class C
{
    public static event Func<int, int>? SomeEvent;
    public static int Invoke(int a) => SomeEvent.Invoke(a);
}

[GenerateDisposifier(typeof(C))]
static partial class C_Disposifier 
{
    // members will be generated
}
```



:::

### About
:::note

Subscribing and unsubscribing C# events with the using-dispose pattern


### Purpose


Disposify generates typed IDisposable subscriptions for events. A subscription is automatically removed when its disposable scope ends.





### How to Use


```csharp showLineNumbers


var publisher = new Publisher();





using (publisher.Disposify().Changed(value =>


{


    Console.WriteLine($"Received: {value}");


}))


{


    publisher.Raise("while subscribed");


}





publisher.Raise("after disposal");


```





The source generator replaces the dynamic-looking Disposify call with a performant typed overload.


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **Disposify**
```xml showLineNumbers {16}
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
  </PropertyGroup>

  <PropertyGroup>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Disposify" Version="0.1.3" PrivateAssets="all" />
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Disposify\src\DisposifyDemo\Program.cs" label="Program.cs" >

  This is the use of **Disposify** in *Program.cs*

```csharp showLineNumbers 
using Disposify;

var publisher = new Publisher();

Console.WriteLine("Before subscription:");
publisher.Raise("no listener");

using (publisher.Disposify().Changed(value =>
       Console.WriteLine($"Received: {value}")))
{
    Console.WriteLine("Inside subscription:");
    publisher.Raise("while subscribed");
}

Console.WriteLine("After disposal:");
publisher.Raise("no listener");

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Disposify\src\DisposifyDemo\Publisher.cs" label="Publisher.cs" >

  This is the use of **Disposify** in *Publisher.cs*

```csharp showLineNumbers 
namespace Disposify;

public sealed class Publisher
{
    public event Action<string>? Changed;

    public void Raise(string value)
    {
        Changed?.Invoke(value);
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Disposify\src\DisposifyDemo\obj\GX\Disposify.Generators\Disposify.Generators.DisposifierGenerator\DefaultDisposifierExtension.g.cs" label="DefaultDisposifierExtension.g.cs" >
```csharp showLineNumbers 
namespace Disposify
{
    internal static partial class DisposifyInternal
    {
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Disposify\src\DisposifyDemo\obj\GX\Disposify.Generators\Disposify.Generators.DisposifierGenerator\Disposifiers.g.cs" label="Disposifiers.g.cs" >
```csharp showLineNumbers 
#nullable enable
namespace Disposify
{
    partial class DisposifyInternal
    {
        public static global::Disposify.Generated.Disposify.PublisherDisposifier Disposify(this global::Disposify.Publisher? target) => new global::Disposify.Generated.Disposify.PublisherDisposifier(target);
    }
}
namespace Disposify.Generated
{
    namespace Disposify
    {
        internal readonly struct PublisherDisposifier
        {
            private readonly global::Disposify.Publisher? Target;
            public PublisherDisposifier(global::Disposify.Publisher? target) => Target = target;

            public global::Disposify.Disposable Changed(global::System.Action<string> @delegate)
            {
                Target!.Changed += @delegate;
                return global::Disposify.Disposable.Create(Target, @delegate, static (target, @delegate) => target.Changed -= @delegate);
            }
        }
    \} // namespace Disposify
} // namespace Disposify.Generated

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project Disposify ](/sources/Disposify.zip)

:::


### Share Disposify 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify&quote=Disposify" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify&text=Disposify:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify&title=Disposify" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify&title=Disposify&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FDisposify" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/Disposify

<SameCategory />

