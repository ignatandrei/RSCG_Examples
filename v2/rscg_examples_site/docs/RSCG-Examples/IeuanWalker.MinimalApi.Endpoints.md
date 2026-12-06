---
sidebar_position: 3200
title: 320 - IeuanWalker.MinimalApi.Endpoints
description: Organize Minimal API endpoints into source-generated endpoint classes
slug: /IeuanWalker.MinimalApi.Endpoints
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveAPI.mdx';

# IeuanWalker.MinimalApi.Endpoints  by Ieuan Walker


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/IeuanWalker.MinimalApi.Endpoints?label=IeuanWalker.MinimalApi.Endpoints)](https://www.nuget.org/packages/IeuanWalker.MinimalApi.Endpoints/)
[![GitHub last commit](https://img.shields.io/github/last-commit/IeuanWalker/MinimalApi.Endpoints?label=updated)](https://github.com/IeuanWalker/MinimalApi.Endpoints)
![GitHub Repo stars](https://img.shields.io/github/stars/IeuanWalker/MinimalApi.Endpoints?style=social)

## Details

### Info
:::info

Name: **IeuanWalker.MinimalApi.Endpoints**

A source generator that brings clean, class-based endpoints to ASP.NET Core Minimal APIs. Inspired by FastEndpoints, but source-generated and designed to be as minimal as possible.

Author: Ieuan Walker

NuGet: 
*https://www.nuget.org/packages/IeuanWalker.MinimalApi.Endpoints/*   


You can find more details at https://github.com/IeuanWalker/MinimalApi.Endpoints

Source: https://github.com/IeuanWalker/MinimalApi.Endpoints

:::

### Author
:::note
Ieuan Walker 
![Alt text](https://github.com/IeuanWalker.png)
:::

## Original Readme
:::note

### MinimalApi.Endpoints [![Nuget](https://img.shields.io/nuget/v/IeuanWalker.MinimalApi.Endpoints?style=for-the-badge)](https://www.nuget.org/packages/IeuanWalker.MinimalApi.Endpoints) [![Nuget](https://img.shields.io/nuget/dt/IeuanWalker.MinimalApi.Endpoints?style=for-the-badge)](https://www.nuget.org/packages/IeuanWalker.MinimalApi.Endpoints) [![License: MIT](https://img.shields.io/badge/License-MIT-green.svg?style=for-the-badge)](https://opensource.org/licenses/MIT)


[![Read the docs](https://img.shields.io/badge/wiki-read%20the%20docs-blue?style=for-the-badge)](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki)

**MinimalApi.Endpoints** is a source generator that lets you write clean, class-based endpoints for .NET Minimal APIs - no runtime reflection, no boilerplate. Inspired by [FastEndpoints](https://github.com/FastEndpoints/FastEndpoints), but fully **source-generated** and gives you complete control.

###### Why Use This?
- **🚀 Zero Runtime Overhead** - Everything is source-generated; no reflection, no hidden costs
- **🏗️ Clean Architecture** - Organise endpoints into testable, maintainable classes, which nudges you towards [REPR Design Pattern (Request-Endpoint-Response)](https://deviq.com/design-patterns/repr-design-pattern) and [Vertical Slice Architecture](https://www.milanjovanovic.tech/blog/vertical-slice-architecture)
- **🔧 Full Control**: Complete access to `RouteHandlerBuilder` and `RouteGroupBuilder` - it's just Minimal APIs underneath
- **📁 Better Organization** - [Group](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki/Grouping) endpoints clearly; perfect for large projects
- **✅ Built-In Validation** - Support [DataAnnotations](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki/Data-annotations) and [FluentValidation](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki/Fluent-validation) out of the box
- **🔓 No Lock-In** - Copy the generated code and remove the library anytime - you own the output

###### How It Works _(The [wiki](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki/How-does-it-work) has the full explanation, but here's a quick overview)_
1. **Create endpoint classes** implementing one of the [endpoint interfaces](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki/Interfaces)
2. **Source generator scans** your assembly at compile time
3. **Generates extension methods** for dependency injection and route mapping
4. **Call the extensions** in your `Program.cs`:

```csharp
var builder = WebApplication.CreateBuilder();
builder.AddEndpoints(); // Registers endpoints as services

var app = builder.Build();
app.MapEndpoints();     // Maps all routes
```

That's it! Your endpoints are now mapped with zero runtime reflection.

###### Full access to configure your endpoints
You have complete access to the `RouteHandlerBuilder`, so you can configure endpoints exactly like standard Minimal APIs:

```csharp
public class HelloWorldEndpoint : IEndpoint<RequestModel, ResponseModel>
{
    public static void Configure(RouteHandlerBuilder builder)
    {
        builder
            .Post("/HelloWorld")
            .RequestFromBody()
            .WithName("CreateHelloWorld") // optional, automatically set for you if not set
            .WithTags("HelloWorld") // optional, automatically set for you if not set
            .WithSummary("Creates a hello world")
            .WithDescription("Creates a new world in the system")
            .Produces<ResponseModel>(201)
            .Produces(400)
            .Produces(409)
            .ProducesValidationProblem()
            .RequireAuthorization()
            .RequireCors("MyPolicy")
            .CacheOutput(TimeSpan.FromMinutes(5));
    }

    public async Task<ResponseModel> Handle(RequestModel request, CancellationToken ct)
    {
        // Your implementation
        return new ResponseModel();
    }
}
```



📖 **[Read Full Documentation & Examples →](https://github.com/IeuanWalker/MinimalApi.Endpoints/wiki)**


###### Contributing
Contributions are welcome! Please feel free to open an issue or submit a Pull Request _(start with an issue if it's a significant change)_.

###### License
This project is licensed under the MIT License.


:::

### About
:::note

Organize Minimal API endpoints into source-generated endpoint classes


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **IeuanWalker.MinimalApi.Endpoints**
```xml showLineNumbers {12}
<Project Sdk="Microsoft.NET.Sdk.Web">

  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="IeuanWalker.MinimalApi.Endpoints" Version="1.6.1" />
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IeuanWalker.MinimalApi.Endpoints\src\MinimalApiEndpointsDemo\Program.cs" label="Program.cs" >

  This is the use of **IeuanWalker.MinimalApi.Endpoints** in *Program.cs*

```csharp showLineNumbers 
using IeuanWalker.MinimalApi.Endpoints;
using MinimalApiEndpointsDemo;

var builder = WebApplication.CreateBuilder(args);
builder.AddEndpoints();

var app = builder.Build();
app.MapEndpoints();
app.Run();

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IeuanWalker.MinimalApi.Endpoints\src\MinimalApiEndpointsDemo\HelloWorldEndpoint.cs" label="HelloWorldEndpoint.cs" >

  This is the use of **IeuanWalker.MinimalApi.Endpoints** in *HelloWorldEndpoint.cs*

```csharp showLineNumbers 
using IeuanWalker.MinimalApi.Endpoints;

namespace MinimalApiEndpointsDemo;

public sealed class HelloWorldEndpoint : IEndpointWithoutRequest<string>
{
    public static void Configure(RouteHandlerBuilder builder)
    {
        builder.Get("/hello").WithName("HelloWorld");
    }

    public Task<string> Handle(CancellationToken ct)
    {
        return Task.FromResult("Hello Ignat Andrei !");
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\IeuanWalker.MinimalApi.Endpoints\src\MinimalApiEndpointsDemo\obj\GX\IeuanWalker.MinimalApi.Endpoints.Generator\IeuanWalker.MinimalApi.Endpoints.Generator.EndpointGenerator\EndpointExtensions.g.cs" label="EndpointExtensions.g.cs" >
```csharp showLineNumbers 
// <auto-generated>
//   Generated by the IeuanWalker.MinimalApi.Endpoints
//   https://github.com/IeuanWalker/IeuanWalker.MinimalApi.Endpoints
// </auto-generated>

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Threading;

namespace MinimalApiEndpointsDemo;

#pragma warning disable ASP0018 // Disable specific ASP.NET analyzer that warns about unused route parameters in generated handlers

public static class EndpointExtensions
{
	public static IHostApplicationBuilder AddEndpoints(this IHostApplicationBuilder builder) => builder.AddEndpointsFromMinimalApiEndpointsDemo();
	public static IHostApplicationBuilder AddEndpointsFromMinimalApiEndpointsDemo(this IHostApplicationBuilder builder)
	{
		builder.Services.AddScoped<global::MinimalApiEndpointsDemo.HelloWorldEndpoint>();

		return builder;
	}

	public static WebApplication MapEndpoints(this WebApplication app) => app.MapEndpointsFromMinimalApiEndpointsDemo();
	public static WebApplication MapEndpointsFromMinimalApiEndpointsDemo(this WebApplication app)
	{
		// GET: /hello
		RouteHandlerBuilder get_Hello_0 = app
			.MapGet("/hello", async (
				[FromServices] global::MinimalApiEndpointsDemo.HelloWorldEndpoint endpoint,
				CancellationToken ct) => await endpoint.Handle(ct))
			.WithTags("Hello");

		global::MinimalApiEndpointsDemo.HelloWorldEndpoint.Configure(get_Hello_0);

		return app;
	}
}

#pragma warning restore ASP0018

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project IeuanWalker.MinimalApi.Endpoints ](/sources/IeuanWalker.MinimalApi.Endpoints.zip)

:::


### Share IeuanWalker.MinimalApi.Endpoints 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints&quote=IeuanWalker.MinimalApi.Endpoints" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints&text=IeuanWalker.MinimalApi.Endpoints:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints&title=IeuanWalker.MinimalApi.Endpoints" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints&title=IeuanWalker.MinimalApi.Endpoints&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FIeuanWalker.MinimalApi.Endpoints" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/IeuanWalker.MinimalApi.Endpoints

<SameCategory />

