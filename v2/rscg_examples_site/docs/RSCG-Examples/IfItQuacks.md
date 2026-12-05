---
sidebar_position: 3170
title: 317 - IfItQuacks
description: Compile-time checked structural duck typing
slug: /IfItQuacks
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveInterface.mdx';

# IfItQuacks  by Steven Giesel


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/IfItQuacks?label=IfItQuacks)](https://www.nuget.org/packages/IfItQuacks/)
[![GitHub last commit](https://img.shields.io/github/last-commit/linkdotnet/IfItQuacks?label=updated)](https://github.com/linkdotnet/IfItQuacks)
![GitHub Repo stars](https://img.shields.io/github/stars/linkdotnet/IfItQuacks?style=social)

## Details

### Info
:::info

Name: **IfItQuacks**

Compile-time checked structural (duck) typing for C# via a Roslyn source generator and interceptors.

Author: Steven Giesel

NuGet: 
*https://www.nuget.org/packages/IfItQuacks/*   


You can find more details at https://github.com/linkdotnet/IfItQuacks

Source: https://github.com/linkdotnet/IfItQuacks

:::

### Author
:::note
Steven Giesel 
![Alt text](https://github.com/linkdotnet.png)
:::

## Original Readme
:::note

<p align="center">
  <img src="https://raw.githubusercontent.com/linkdotnet/IfItQuacks/main/assets/showcase.webp" alt="IfItQuacks: any class and anonymous types satisfy an interface, mismatches fail the build" />
</p>

### IfItQuacks

[![Nuget](https://img.shields.io/nuget/dt/IfItQuacks?style=flat-square)](https://www.nuget.org/packages/IfItQuacks/)
[![GitHub tag](https://img.shields.io/github/v/tag/linkdotnet/IfItQuacks?include_prereleases&logo=github&style=flat-square)](https://github.com/linkdotnet/IfItQuacks/releases)

Compile-time checked structural (duck) typing for C#: "If it walks like a duck and quacks like a duck, it's a duck."

###### Getting Started

> dotnet add package IfItQuacks

Requires Visual Studio 2022 17.13 or the .NET SDK 9.0.200 or later.

Declare an interface, mark a method as duck-typed and pass in anything that fits - no attributes on the interface or the types:

```csharp
using IfItQuacks;

public interface INamed
{
    string Name \{ get; }
}

public class Person \{ public string Name => "Steven"; }
public class Mallard \{ public string Name => "Donald"; }

public partial class Greeter
{
    [DuckTyped]
    public string Greet(INamed first, INamed second, string greeting = "Hello") =>
        $"{greeting}, {first.Name} and {second.Name}!";
}

new Greeter().Greet(new Person(), new Mallard()); // Hello, Steven and Donald!
```

Neither `Person` nor `Mallard` implements `INamed`. The generator verifies at compile time that both have a matching `Name` and redirects the call through small generated adapters - no reflection, no `dynamic`. A type that doesn't fit is a build error.

To keep a duck-typed value around, convert it explicitly:

```csharp
List<INamed> names = [Duck.As<INamed>(new Person()), Duck.As<INamed>(new Mallard())];
```

###### Highlights

######### Anonymous types

Like object literals in TypeScript, anonymous types are ducks too - perfect for tests and quick stubs:

```csharp
new Greeter().Greet(new \{ Name = "Steven" }, new Mallard());

IPerson stub = Duck.As<IPerson>(new \{ Name = "Donald", Age = 90 });
```

######### Compatible, not identical

Members only have to fit, just like an assignment would:

```csharp
public interface IInventory
{
    IEnumerable<string> Items \{ get; }
    long Count();
    void Add(string item);
}

public class Warehouse
{
    public List<string> Items \{ get; \} = [];                  // List<string> -> IEnumerable<string>
    public int Count() => Items.Count;                        // int -> long
    public bool Add(object item) \{ Items.Add($"{item}"); return true; \} // string -> object, result discarded
}
```

######### Test doubles without a mocking library

A member holding a delegate satisfies an interface method, `Duck.Stub` throws for everything that is missing, and `Duck.Merge` replaces a single member of a real object:

```csharp
var repository = Duck.Stub<IRepository>(new \{ Find = (Func<int, Order?>)(id => new Order(id, "Rubber duck")) });

Order? saved = null;
var spy = Duck.Merge<IRepository>(new \{ Save = (Action<Order>)(order => saved = order) }, realRepository);
```

######### Copies, not only views

`Duck.As` returns a view that forwards; `Duck.To` builds a value of its own, verified the same way:

```csharp
public record CustomerDto(string Name, string Email);

var dto = Duck.To<CustomerDto>(customer); // new CustomerDto(customer.Name, customer.Email)
```

######### Types derived from types

`Pick`, `Omit`, `Partial`, `Readonly` and intersections, like TypeScript's mapped types. A derived
interface would be dead weight in C# - under structural typing every fitting type satisfies it:

```csharp
[DuckShape<Customer>(Omit = [nameof(Customer.PasswordHash)], Readonly = true)]
public partial interface ICustomerView;   // int Id \{ get; \} string Name \{ get; \} string Email \{ get; }

Render(new Customer());                                // the entity
Render(new CustomerRow(2, "Donald", "d@example.com")); // a DTO
Render(new \{ Id = 3, Name = "Daisy", Email = "" });    // an object literal
```

See [Mapped shapes](https://linkdotnet.github.io/IfItQuacks/articles/mapped_shapes.html).

######### Zero-allocation duck typing

Write the duck type as a constrained type parameter and the adapter is passed as a *type argument*
instead of an interface - nothing is boxed, and the runtime specializes the method per shape:

```csharp
[DuckTyped]
public static int Describe<T>(T person) where T : IPerson => person.Name.Length + person.Age;

Ops.Describe(new Person());   // same call, 0 bytes allocated
```

Measured per 1000 calls: `3,694 ns` and 24,000 B as an interface parameter, `562 ns` and nothing as a
constraint - the same as putting the concrete type in the signature. With three shapes sharing one
method it is `10,459 ns` against `3,005 ns`, because a constrained call has no virtual dispatch left to
guess. See [Constrained duck typing](https://linkdotnet.github.io/IfItQuacks/articles/constrained_duck_typing.html).

######### Fields count as properties

```csharp
public class LegacyPerson \{ public string Name = ""; }

new Greeter().Greet(new LegacyPerson \{ Name = "Steven" }, new Mallard());
```

######### Equality

Adapters of the same instance are equal and hash alike, so they work as dictionary keys and in sets; `ToString` is forwarded. An adapter never equals the original itself - `Duck.Unwrap` gives you that back:

```csharp
var person = new Person();
Duck.As<INamed>(person).Equals(Duck.As<INamed>(person)); // true
Duck.As<INamed>(person).Equals(person);                  // false
Duck.Unwrap(Duck.As<INamed>(person)) is Person;          // true
```

######### And more

- Any interface works, including framework ones: `Duck.As<IDisposable>(x)`, `IEnumerable<T>` parameters, ...
- Extension methods: `[DuckTyped] static string Greet(this INamed n)` makes `person.Greet()` work
- Sequences are adapted element by element, so a `List<Person>` is an `IEnumerable<INamed>`
- Interface parameters that don't need duck typing (an `ILogger`, say) keep accepting implementations, `null` and default values
- Generic interfaces (`IContainer<T>`) and generic `[DuckTyped]` methods with inferred type arguments
- Events, indexers and default interface members
- Delegates, lambdas and method groups for single-method interfaces - and `[DuckTyped]` methods as delegates
- `static abstract` members and operators through duck-typed constraints (`where T : IAddable<T>`), generic math included
- Instance and static methods, `ref`/`out`, `params`, default values and named arguments
- Zero setup: install the package, no project file changes
- Cheap at build time: ~0.4 ms per duck-typed call site, nearly nothing when unused ([Benchmarks](https://linkdotnet.github.io/IfItQuacks/articles/benchmarks.html#compile-time-cost))

###### Documentation

- [Getting started](https://linkdotnet.github.io/IfItQuacks/articles/getting_started.html)
- [How does it work?](https://linkdotnet.github.io/IfItQuacks/articles/concepts.html) - including what gets allocated
- [Diagnostics](https://linkdotnet.github.io/IfItQuacks/articles/diagnostics.html)
- [Benchmarks](https://linkdotnet.github.io/IfItQuacks/articles/benchmarks.html)
- [Mapped shapes](https://linkdotnet.github.io/IfItQuacks/articles/mapped_shapes.html) - Pick, Omit, Partial, Readonly
- [Constrained duck typing](https://linkdotnet.github.io/IfItQuacks/articles/constrained_duck_typing.html) - the allocation-free form
- [Known limitations](https://linkdotnet.github.io/IfItQuacks/articles/known_limitations.html)

Runnable examples live in [`samples`](https://github.com/linkdotnet/IfItQuacks/tree/main/samples).

###### Support & Contributing

Thanks to all [contributors](https://github.com/linkdotnet/IfItQuacks/graphs/contributors) and people that are creating bug-reports and valuable input:

<a href="https://github.com/linkdotnet/IfItQuacks/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=linkdotnet/IfItQuacks" alt="Supporters" />
</a>


:::

### About
:::note

Compile-time checked structural duck typing


Adapting classes and anonymous types to interfaces without implementing them


Generating interface adapters without reflection or dynamic


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **IfItQuacks**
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
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="IfItQuacks" Version="1.6.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IfItQuacks\src\IfItQuacksDemo\Program.cs" label="Program.cs" >

  This is the use of **IfItQuacks** in *Program.cs*

```csharp showLineNumbers 
using IfItQuacks;

var greeter = new Greeter();

Console.WriteLine(greeter.Greet(new Person(), new Mallard()));
Console.WriteLine(greeter.Greet(new \{ Name = "Andrei" }, new Mallard()));

public interface INamed
{
    string Name \{ get; }
}

public sealed class Person
{
    public string Name => "Ignat";
}

public sealed class Mallard
{
    public string Name => "Donald";
}

public partial class Greeter
{
    [DuckTyped]
    public string Greet(INamed first, INamed second) =>
        $"{first.Name} and {second.Name}";
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IfItQuacks\src\IfItQuacksDemo\obj\GX\IfItQuacks.Generator\IfItQuacks.Generator.IfItQuacksGenerator\IfItQuacks.Adapters.g.cs" label="IfItQuacks.Adapters.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable
namespace IfItQuacks.Generated
{
    internal readonly struct ShapeAdapter_INamed_Anonymous_new___Name___default_string____ : global::INamed, global::IfItQuacks.IDuckAdapter
    {
        private readonly object _value;
        public ShapeAdapter_INamed_Anonymous_new___Name___default_string____(object value) => _value = value;
        object? global::IfItQuacks.IDuckAdapter.Value => _value;
        string global::INamed.Name \{ get => __CastByExample(_value, static () => new \{ Name = default(string)! }).Name; }
        public override bool Equals(object? obj) => obj is ShapeAdapter_INamed_Anonymous_new___Name___default_string____ other && global::System.Object.Equals(_value, other._value);
        public override int GetHashCode() => _value?.GetHashCode() ?? 0;
        public override string ToString() => _value?.ToString() ?? string.Empty;
        private static T __CastByExample<T>(object value, global::System.Func<T> example) => (T)value;
    }
    internal readonly struct ShapeAdapter_INamed_Mallard : global::INamed, global::IfItQuacks.IDuckAdapter
    {
        private readonly Mallard _value;
        public ShapeAdapter_INamed_Mallard(Mallard value) => _value = value;
        object? global::IfItQuacks.IDuckAdapter.Value => _value;
        string global::INamed.Name \{ get => _value.Name; }
        public override bool Equals(object? obj) => obj is ShapeAdapter_INamed_Mallard other && global::System.Object.Equals(_value, other._value);
        public override int GetHashCode() => _value?.GetHashCode() ?? 0;
        public override string ToString() => _value?.ToString() ?? string.Empty;
    }
    internal readonly struct ShapeAdapter_INamed_Person : global::INamed, global::IfItQuacks.IDuckAdapter
    {
        private readonly Person _value;
        public ShapeAdapter_INamed_Person(Person value) => _value = value;
        object? global::IfItQuacks.IDuckAdapter.Value => _value;
        string global::INamed.Name \{ get => _value.Name; }
        public override bool Equals(object? obj) => obj is ShapeAdapter_INamed_Person other && global::System.Object.Equals(_value, other._value);
        public override int GetHashCode() => _value?.GetHashCode() ?? 0;
        public override string ToString() => _value?.ToString() ?? string.Empty;
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IfItQuacks\src\IfItQuacksDemo\obj\GX\IfItQuacks.Generator\IfItQuacks.Generator.IfItQuacksGenerator\IfItQuacks.Fallback.Greeter.Greet.g.cs" label="IfItQuacks.Fallback.Greeter.Greet.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable
public partial class Greeter
{
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] [global::System.Runtime.CompilerServices.OverloadResolutionPriorityAttribute(-1)]
    public string Greet<TDuck0>(TDuck0 first, INamed second)
    {
        return Greet(first is global::INamed __duck0 ? __duck0 : throw new global::IfItQuacks.DuckTypeMismatchException(typeof(TDuck0), typeof(global::INamed)), second);
    }
    
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] [global::System.Runtime.CompilerServices.OverloadResolutionPriorityAttribute(-1)]
    public string Greet<TDuck1>(INamed first, TDuck1 second)
    {
        return Greet(first, second is global::INamed __duck1 ? __duck1 : throw new global::IfItQuacks.DuckTypeMismatchException(typeof(TDuck1), typeof(global::INamed)));
    }
    
    [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)] [global::System.Runtime.CompilerServices.OverloadResolutionPriorityAttribute(-1)]
    public string Greet<TDuck0, TDuck1>(TDuck0 first, TDuck1 second)
    {
        return Greet(first is global::INamed __duck0 ? __duck0 : throw new global::IfItQuacks.DuckTypeMismatchException(typeof(TDuck0), typeof(global::INamed)), second is global::INamed __duck1 ? __duck1 : throw new global::IfItQuacks.DuckTypeMismatchException(typeof(TDuck1), typeof(global::INamed)));
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IfItQuacks\src\IfItQuacksDemo\obj\GX\IfItQuacks.Generator\IfItQuacks.Generator.IfItQuacksGenerator\IfItQuacks.Interceptors.g.cs" label="IfItQuacks.Interceptors.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable
// <auto-generated/>
#pragma warning disable CS9113 // positional parameters are read by the compiler itself, not by this type
namespace System.Runtime.CompilerServices
{
    [System.AttributeUsage(System.AttributeTargets.Method, AllowMultiple = true)]
    file sealed class InterceptsLocationAttribute(int version, string data) : System.Attribute
    {
    }
}
#pragma warning restore CS9113
namespace IfItQuacks.Generated
{
    file static class IfItQuacksInterceptors
    {

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "8czW9B7OV3hWOywLTssy9E8AAABQcm9ncmFtLmNz")]
        public static string Interceptor_1(this global::Greeter @this, Person first, Mallard second)
        {
            return @this.Greet((global::INamed)(new global::IfItQuacks.Generated.ShapeAdapter_INamed_Person(first)), (global::INamed)(new global::IfItQuacks.Generated.ShapeAdapter_INamed_Mallard(second)));
        }

        [global::System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "8czW9B7OV3hWOywLTssy9I8AAABQcm9ncmFtLmNz")]
        public static string Interceptor_2<TDuck0, TDuck1>(this global::Greeter @this, TDuck0 first, TDuck1 second)
        {
            return @this.Greet((global::INamed)(new global::IfItQuacks.Generated.ShapeAdapter_INamed_Anonymous_new___Name___default_string____((object)first!)), (global::INamed)(new global::IfItQuacks.Generated.ShapeAdapter_INamed_Mallard((Mallard)(object)second!)));
        }
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IfItQuacks\src\IfItQuacksDemo\obj\GX\IfItQuacks.Generator\IfItQuacks.Generator.IfItQuacksGenerator\IfItQuacksAttributes.g.cs" label="IfItQuacksAttributes.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable
namespace IfItQuacks
{
    /// <summary>Marks a method whose interface parameters accept any type that structurally
    /// matches the interface, verified at compile time and dispatched via generated interceptors.</summary>
    [System.AttributeUsage(System.AttributeTargets.Method)]
    internal sealed class DuckTypedAttribute : System.Attribute
    {
    }

    /// <summary>Fills a partial interface with members derived from <typeparamref name="TSource"/>.
    /// Because matching is structural, every type carrying those members satisfies the result.</summary>
    [System.AttributeUsage(System.AttributeTargets.Interface, AllowMultiple = true)]
    internal sealed class DuckShapeAttribute<TSource> : System.Attribute
    {
        /// <summary>Only these members are derived. Mutually exclusive with <see cref="Omit"/>.</summary>
        public string[] Pick \{ get; set; \} = new string[0];

        /// <summary>Every member except these is derived. Mutually exclusive with <see cref="Pick"/>.</summary>
        public string[] Omit \{ get; set; \} = new string[0];

        /// <summary>Makes every derived member's type nullable.</summary>
        public bool Optional \{ get; set; }

        /// <summary>Drops the setters of the derived properties and indexers.</summary>
        public bool Readonly \{ get; set; }

        /// <summary>Derives methods, events and indexers as well, not only properties and fields.</summary>
        public bool IncludeMethods \{ get; set; }
    }

    /// <summary>Converts values to interfaces they structurally satisfy.</summary>
    internal static class Duck
    {
        /// <summary>Returns <paramref name="value"/> as <typeparamref name="TShape"/>. The call is verified at compile time and
        /// replaced by a generated adapter, or by a plain cast if the value already implements the interface.</summary>
        public static TShape As<TShape>(object value) where TShape : class
        {
            return value as TShape ?? throw new DuckTypeMismatchException(value?.GetType() ?? typeof(object), typeof(TShape));
        }

        /// <summary>Copies <paramref name="value"/> into a new <typeparamref name="TTarget"/> built from the members of the
        /// same name. The call is verified at compile time; unlike <see cref="As{TShape}(object)"/> this does not forward.</summary>
        public static TTarget To<TTarget>(object value)
        {
            return value is TTarget target
                ? target
                : throw new DuckTypeMismatchException(value?.GetType() ?? typeof(object), typeof(TTarget));
        }

        /// <summary>Returns <typeparamref name="TShape"/> built from several values, taking every member from the first
        /// value that provides it. The call is verified at compile time and replaced by a generated adapter.</summary>
        public static TShape Merge<TShape>(object first, object second) where TShape : class
        {
            return first as TShape ?? second as TShape ??
                throw new DuckTypeMismatchException(first?.GetType() ?? typeof(object), typeof(TShape));
        }

        /// <inheritdoc cref="Merge{TShape}(object, object)"/>
        public static TShape Merge<TShape>(object first, object second, object third) where TShape : class
        {
            return first as TShape ?? second as TShape ?? third as TShape ??
                throw new DuckTypeMismatchException(first?.GetType() ?? typeof(object), typeof(TShape));
        }

        /// <summary>Returns a test double for <typeparamref name="TShape"/>: members <paramref name="value"/> provides are
        /// forwarded to it, every other member throws <see cref="DuckStubException"/> when it is used.</summary>
        public static TShape Stub<TShape>(object value) where TShape : class
        {
            return value as TShape ?? throw new DuckTypeMismatchException(value?.GetType() ?? typeof(object), typeof(TShape));
        }

        /// <summary>Returns a test double for <typeparamref name="TShape"/> whose members all throw <see cref="DuckStubException"/>.</summary>
        public static TShape Stub<TShape>() where TShape : class
        {
            throw new DuckTypeMismatchException(typeof(object), typeof(TShape));
        }

        /// <summary>Returns the original instance behind a generated adapter, or <paramref name="value"/> itself
        /// if it is not an adapter (e.g. because its type already implements the interface).</summary>
        public static object? Unwrap(object? value) => value is IDuckAdapter adapter ? adapter.Value : value;
    }

    /// <summary>Implemented by every generated adapter to expose the instance it forwards to.</summary>
    [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
    internal interface IDuckAdapter
    {
        object? Value \{ get; }
    }

    /// <summary>Thrown when a member of a <see cref="Duck.Stub{TShape}()"/> that nothing implements is used.</summary>
    internal sealed class DuckStubException : System.NotImplementedException
    {
        public DuckStubException(string member)
            : base($"Member '{member}' is not implemented by this duck stub.")
        {
        }
    }

    /// <summary>Thrown when a call that couldn't be verified at compile time (e.g. from generic code)
    /// receives a value that doesn't implement the interface at runtime. Verified mismatches are build errors instead.</summary>
    internal sealed class DuckTypeMismatchException : System.Exception
    {
        public DuckTypeMismatchException(System.Type actualType, System.Type shapeType)
            : base($"Type '{actualType}' does not implement '{shapeType}' and could not be duck-typed at compile time.")
        {
        }
    }
}
```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project IfItQuacks ](/sources/IfItQuacks.zip)

:::


### Share IfItQuacks 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks&quote=IfItQuacks" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks&text=IfItQuacks:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks&title=IfItQuacks" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks&title=IfItQuacks&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIfItQuacks" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/IfItQuacks

<SameCategory />

