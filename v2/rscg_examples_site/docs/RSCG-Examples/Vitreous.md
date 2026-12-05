---
sidebar_position: 3160
title: 316 - Vitreous
description: Generating mediator handler registration and dispatch code without runtime reflection.
slug: /Vitreous
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveMediator.mdx';

# Vitreous  by Dom Duva


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/Vitreous.SourceGeneration?label=Vitreous.SourceGeneration)](https://www.nuget.org/packages/Vitreous.SourceGeneration/)
[![GitHub last commit](https://img.shields.io/github/last-commit/DomDuva/Vitreous?label=updated)](https://github.com/DomDuva/Vitreous)
![GitHub Repo stars](https://img.shields.io/github/stars/DomDuva/Vitreous?style=social)

## Details

### Info
:::info

Name: **Vitreous**

Roslyn source generator for Vitreous — zero-reflection handler dispatch and DI registration.

Author: Dom Duva

NuGet: 
*https://www.nuget.org/packages/Vitreous.SourceGeneration/*   


You can find more details at https://domduva.github.io/Vitreous/

Source: https://github.com/DomDuva/Vitreous

:::

### Author
:::note
Dom Duva 
![Alt text](https://github.com/DomDuva.png)
:::

## Original Readme
:::note

![Vitreous logo](https://raw.githubusercontent.com/DomDuva/Vitreous/main/src/icon.png)

### Vitreous

[![Vitreous](https://img.shields.io/nuget/v/Vitreous.svg?label=Vitreous)](https://www.nuget.org/packages/Vitreous)
[![Downloads](https://img.shields.io/nuget/dt/Vitreous.svg?label=downloads)](https://www.nuget.org/packages/Vitreous)

[![SourceGeneration](https://img.shields.io/nuget/v/Vitreous.SourceGeneration.svg?label=SourceGeneration)](https://www.nuget.org/packages/Vitreous.SourceGeneration)
[![DevUI](https://img.shields.io/nuget/v/Vitreous.DevUI.svg?label=DevUI)](https://www.nuget.org/packages/Vitreous.DevUI)
[![Caching](https://img.shields.io/nuget/v/Vitreous.Caching.svg?label=Caching)](https://www.nuget.org/packages/Vitreous.Caching)
[![Caching.Redis](https://img.shields.io/nuget/v/Vitreous.Caching.Redis.svg?label=Caching.Redis)](https://www.nuget.org/packages/Vitreous.Caching.Redis)
[![FluentValidation](https://img.shields.io/nuget/v/Vitreous.FluentValidation.svg?label=FluentValidation)](https://www.nuget.org/packages/Vitreous.FluentValidation)
[![Templates](https://img.shields.io/nuget/v/Vitreous.Templates.svg?label=Templates)](https://www.nuget.org/packages/Vitreous.Templates)
[![Docs](https://img.shields.io/badge/docs-domduva.github.io%2FVitreous-0e7490)](https://domduva.github.io/Vitreous/)

A high-performance, source-generated mediator for .NET — a modern alternative to MediatR with zero runtime reflection, first-class caching, and a built-in developer UI. Supports .NET 8, 9, 10 and 11.

**Documentation: [domduva.github.io/Vitreous](https://domduva.github.io/Vitreous/)** — guides, concepts, the API reference and a step-by-step tutorial.

###### Packages

| Package | Purpose | Docs |
|---|---|---|
| `Vitreous` | Core mediator: commands, queries, notifications, pipeline behaviors, Result type | [Concepts](https://domduva.github.io/Vitreous/concepts/messages/) |
| `Vitreous.SourceGeneration` | Roslyn incremental generator — eliminates all runtime reflection | [Source generator](https://domduva.github.io/Vitreous/concepts/source-generator/) |
| `Vitreous.DevUI` | Embedded developer dashboard: live traces, logs, cache hit indicators | [Developer UI](https://domduva.github.io/Vitreous/guides/developer-ui/) |
| `Vitreous.Caching` | Pipeline behaviors for `IDistributedCache`-backed query caching | [Caching](https://domduva.github.io/Vitreous/guides/caching/) |
| `Vitreous.Caching.Redis` | Redis backend with tag-based bulk invalidation | [Caching](https://domduva.github.io/Vitreous/guides/caching/) |
| `Vitreous.FluentValidation` | Pipeline behaviors that run FluentValidation validators before the handler | [Validation](https://domduva.github.io/Vitreous/guides/validation/) |
| `Vitreous.Agents` | Commands and queries as tools for AI agents (Agent Framework, Microsoft.Extensions.AI), with approval by risk level, an audit trail, call budgets and dry runs. Experimental API | [Changelog](https://github.com/DomDuva/Vitreous/blob/main/CHANGELOG.md) |
| `Vitreous.Agents.Mcp` | Serves the agent tools from a Model Context Protocol server, with approval through MCP elicitation. Experimental API | [Changelog](https://github.com/DomDuva/Vitreous/blob/main/CHANGELOG.md) |
| `Vitreous.Templates` | `dotnet new` templates for new projects, and for the messages and behaviors you add to them | [Project templates](https://domduva.github.io/Vitreous/guides/templates/) |

---

###### Quick start

Three steps from an empty project to a working dispatch.

**1. Install** (in the project that contains `Program.cs`):

```
dotnet add package Vitreous
dotnet add package Vitreous.SourceGeneration
```

**2. Define a message and its handler** anywhere in your project:

```csharp
using Vitreous;
using Vitreous.Abstractions;

public sealed record CreateOrderCommand(string Customer) : ICommand<Guid>;

public sealed class CreateOrderHandler : ICommandHandler<CreateOrderCommand, Guid>
{
    public ValueTask<Result<Guid>> Handle(CreateOrderCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Customer))
            return new(Error.Validation("Customer is required."));

        return new(Guid.NewGuid()); // T converts to Result<T> implicitly
    }
}
```

**3. Register and dispatch:**

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddVitreousHandlers(); // generated at build time — finds every handler

var app = builder.Build();

app.MapPost("/orders", async (CreateOrderCommand cmd, ISender sender, CancellationToken ct) =>
{
    var result = await sender.Send(cmd, ct);
    return result.Match(
        id  => Results.Created($"/orders/{id}", new \{ id }),
        err => Results.BadRequest(new \{ err.Code, err.Message }));
});

app.Run();
```

That's it. No attributes, no assembly scanning, and the compiler warns you (`VIT001`) if a command or query has no handler.

> **Starting a new project?** The [templates](#templates) create one with all of this already set up.

> **No source generator?** Call `AddVitreousHandlers(typeof(Program).Assembly)` instead and handlers are discovered by reflection at startup. See [Registration methods](https://domduva.github.io/Vitreous/concepts/registration/).

---

###### Templates

```
dotnet new install Vitreous.Templates
dotnet new vitreous-api -n Shop
```

| Template | Creates |
|---|---|
| `vitreous-api` | A minimal API in vertical slices |
| `vitreous-mvc` | An MVC app (controllers and views) in vertical slices |
| `vitreous-razor` | A Razor Pages app in vertical slices |
| `vitreous-blazor` | A Blazor Web App (interactive server) in vertical slices |
| `vitreous-grpc` | A gRPC service in vertical slices |
| `vitreous-console` | A command-line app in vertical slices |
| `vitreous-worker` | A background service in vertical slices |
| `vitreous-clean` | A layered solution (Domain, Application, Infrastructure) with a host: `--host api`, `mvc`, `razor`, `blazor`, `grpc`, `console` or `worker` |
| `vitreous-command`, `vitreous-query`, `vitreous-notification`, `vitreous-behavior` | A message and its handler, or a pipeline behavior, in an existing project |

Every project template takes `-f net8.0` to `net11.0`, `--validation` and `--tests`. Most also take `--caching none|memory|redis`. `vitreous-api` and `vitreous-clean` take `--database sqlite|postgres|sqlserver|mysql`, and `vitreous-api` takes `--aot`. The web templates and `vitreous-clean` take `--aspire`, which adds an Aspire AppHost that runs the app with its database and Redis, and shows Vitreous' traces and metrics on the Aspire dashboard. Start with vertical slices; pick `vitreous-clean` when you have business rules to keep apart from the database and the app around them. See [Project templates](https://domduva.github.io/Vitreous/guides/templates/) for every option and what is in each project.

---

###### Performance

Dispatch against MediatR on .NET 11.0.0 (Intel Xeon Silver 4114, 2.2 GHz). Source: [`benchmark/Vitreous.Benchmarks`](https://github.com/DomDuva/Vitreous/tree/main/benchmark/Vitreous.Benchmarks).

| Scenario | MediatR | Vitreous |
|---|---|---|
| Send query | 159.2 ns / 192 B | 102.0 ns / **0 B** |
| Send query (200+ handlers registered) | 146.9 ns / 192 B | 109.1 ns / **0 B** |
| Send void command | 166.6 ns / 120 B | 86.9 ns / **0 B** |
| Publish notification | 224.0 ns / 272 B | 194.4 ns / **0 B** |
| Send query (+ 1 behavior) | 319.6 ns / 368 B | 128.2 ns / 56 B |
| Stream query (1 item) | 401.5 ns / 496 B | 186.2 ns / 120 B |
| Stream query (10 items) | 898.9 ns / 496 B | 434.5 ns / 120 B |

Dispatch is one lookup on the message's concrete type, so its cost does not grow with the number of registered handlers.

Startup with 200+ handlers registered is **~150× faster** and allocates **~50× less** than MediatR, because `AddVitreousHandlers()` emits direct registration calls at build time. Full results and how to run them: [Performance](https://domduva.github.io/Vitreous/reference/performance/).

---

###### Documentation

Everything lives on the [documentation site](https://domduva.github.io/Vitreous/).

**Getting started**
- [Installation](https://domduva.github.io/Vitreous/getting-started/installation/) — the packages, which ones you need, and how to register them
- [Quick start](https://domduva.github.io/Vitreous/getting-started/quick-start/) — three steps from an empty project to a working dispatch
- [Build your first feature](https://domduva.github.io/Vitreous/getting-started/first-feature/) — a tutorial: command, query, pipeline behavior and endpoints

**Concepts**
- [Messages](https://domduva.github.io/Vitreous/concepts/messages/) — commands, queries, stream queries and notifications
- [Handlers](https://domduva.github.io/Vitreous/concepts/handlers/)
- [Dispatching](https://domduva.github.io/Vitreous/concepts/dispatching/) — `ISender`, `IPublisher` and the stream query helpers
- [Results and errors](https://domduva.github.io/Vitreous/concepts/results-and-errors/) — `Result`, `Result<T>` and `Error`
- [Pipeline behaviors](https://domduva.github.io/Vitreous/concepts/pipeline-behaviors/)
- [Source generator](https://domduva.github.io/Vitreous/concepts/source-generator/) — generated code, multi-project solutions and diagnostics
- [Registration methods](https://domduva.github.io/Vitreous/concepts/registration/) — source-generated vs. reflection-based

**Guides**
- [Project templates](https://domduva.github.io/Vitreous/guides/templates/) for `dotnet new`
- [Validation](https://domduva.github.io/Vitreous/guides/validation/) with FluentValidation
- [Caching](https://domduva.github.io/Vitreous/guides/caching/) with `IDistributedCache` or Redis
- [OpenTelemetry](https://domduva.github.io/Vitreous/guides/opentelemetry/) traces and metrics
- [Native AOT and trimming](https://domduva.github.io/Vitreous/guides/native-aot/)
- [Developer UI](https://domduva.github.io/Vitreous/guides/developer-ui/)
- [Mapping errors to HTTP status codes](https://domduva.github.io/Vitreous/guides/http-error-mapping/)
- [Putting it all together](https://domduva.github.io/Vitreous/guides/putting-it-all-together/)
- [Clean Architecture and DDD](https://domduva.github.io/Vitreous/guides/clean-architecture-ddd/)
- [Agent tools](https://domduva.github.io/Vitreous/guides/agent-tools/): commands and queries as tools for AI agents and MCP clients
- [Coding agents](https://domduva.github.io/Vitreous/guides/coding-agents/): agent skills for Clean Architecture, DDD and agent tools, in the packages
- [Migrating from MediatR](https://domduva.github.io/Vitreous/guides/migrating-from-mediatr/)

**Reference**
- [API reference](https://domduva.github.io/Vitreous/api/) — every public type, generated from the XML docs
- [Options](https://domduva.github.io/Vitreous/reference/options/) · [Diagnostics](https://domduva.github.io/Vitreous/reference/diagnostics/) · [Performance](https://domduva.github.io/Vitreous/reference/performance/)
- [Troubleshooting](https://domduva.github.io/Vitreous/troubleshooting/)
- [Changelog](https://github.com/DomDuva/Vitreous/blob/main/CHANGELOG.md)

---

###### Versioning

Vitreous follows [Semantic Versioning](https://semver.org) from 1.0: a 1.x release doesn't break code that builds against an earlier 1.x. Upgrade `Vitreous` and `Vitreous.SourceGeneration` together; the generated code works with an older or newer core within 1.x, but the same version is what's tested. Two things aren't covered:

- `Vitreous.Agents` and `Vitreous.Agents.Mcp` are marked `[Experimental("VITAGENTS001")]`, and their API can still change in a minor release.
- Types and members in `Vitreous.Internal`, and the `[EditorBrowsable(Never)]` registration methods, exist for the generated code. Don't call them yourself.

Vitreous targets .NET 8, 9, 10 and 11 in one package, and keeps targeting older .NET versions after they leave support.

---

###### License

MIT


:::

### About
:::note

Generating mediator handler registration and dispatch code without runtime reflection.


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **Vitreous**
```xml showLineNumbers {13}
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>obj\GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="10.0.0" />
    <PackageReference Include="Vitreous" Version="1.0.0" />
    <PackageReference Include="Vitreous.SourceGeneration" Version="1.0.0" PrivateAssets="all">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers</IncludeAssets>
    </PackageReference>
  </ItemGroup>
</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Vitreous\src\Program.cs" label="Program.cs" >

  This is the use of **Vitreous** in *Program.cs*

```csharp showLineNumbers 
using Microsoft.Extensions.DependencyInjection;
using Vitreous;
using Vitreous.Abstractions;

var services = new ServiceCollection();
services.AddVitreousHandlers();

using var provider = services.BuildServiceProvider();
var sender = provider.GetRequiredService<ISender>();

var result = await sender.Send(new CreateOrderCommand("Ignat Andrei"));
Console.WriteLine(result.Match(
    id => $"Created order {id}",
    error => $"{error.Code}: {error.Message}"));

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Vitreous\src\CreateOrder.cs" label="CreateOrder.cs" >

  This is the use of **Vitreous** in *CreateOrder.cs*

```csharp showLineNumbers 
using Vitreous;
using Vitreous.Abstractions;

public sealed record CreateOrderCommand(string Customer) : ICommand<string>;

public sealed class CreateOrderHandler : ICommandHandler<CreateOrderCommand, string>
{
    public ValueTask<Result<string>> Handle(CreateOrderCommand command, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(command.Customer))
            return new(Error.Validation("Customer is required."));

        return new(command.Customer +" -" + Guid.NewGuid());
    }
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Vitreous\src\obj\GX\Vitreous.SourceGeneration\Vitreous.SourceGeneration.VitreousGenerator\VitreousDispatcher.g.cs" label="VitreousDispatcher.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable

using System;
using System.Collections.Concurrent;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Vitreous.Abstractions;
using Vitreous.Internal;

namespace Vitreous;

/// <summary>
/// Source-generated dispatcher — zero reflection, fully AOT-compatible.
/// Each message kind has a frozen map from the concrete message type to a typed invoker,
/// so dispatch is one lookup on <c>GetType()</c> with no boxing and no async state machine.
/// </summary>
internal sealed class VitreousDispatcher : ISender, IPublisher
{
    private static readonly FrozenDictionary<Type, Delegate> s_commands = new Dictionary<Type, Delegate>
    {
        [typeof(CreateOrderCommand)] = (Func<IServiceProvider, ICommand<string>, CancellationToken, ValueTask<Result<string>>>)(static (sp, m, ct) => ExecuteCommand<CreateOrderCommand, string>(sp, (CreateOrderCommand)m, ct)),
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<Type, Delegate> s_voidCommands = new Dictionary<Type, Delegate>
    {
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<Type, Delegate> s_queries = new Dictionary<Type, Delegate>
    {
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<Type, Delegate> s_streamQueries = new Dictionary<Type, Delegate>
    {
    }.ToFrozenDictionary();

    private static readonly FrozenDictionary<Type, Delegate> s_notifications = new Dictionary<Type, Delegate>
    {
    }.ToFrozenDictionary();

    // Runtime types with no handler of their own, resolved once to the nearest base type
    // that has one (or null). Exact-type matches never reach these caches.
    private static readonly ConcurrentDictionary<Type, Delegate?> s_derivedCommands = new();
    private static readonly ConcurrentDictionary<Type, Delegate?> s_derivedVoidCommands = new();
    private static readonly ConcurrentDictionary<Type, Delegate?> s_derivedQueries = new();
    private static readonly ConcurrentDictionary<Type, Delegate?> s_derivedStreamQueries = new();
    private static readonly ConcurrentDictionary<Type, Delegate?> s_derivedNotifications = new();

    private readonly IServiceProvider _services;
    private readonly bool _parallelPublish;

    public VitreousDispatcher(IServiceProvider services, VitreousOptions options)
    {
        _services = services;
        _parallelPublish = options.NotificationPublishStrategy == NotificationPublishStrategy.Parallel;
    }

    /// <inheritdoc/>
    public ValueTask<Result<TResult>> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (Find(s_commands, s_derivedCommands, command.GetType())
            is Func<IServiceProvider, ICommand<TResult>, CancellationToken, ValueTask<Result<TResult>>> invoker)
            return DispatchTelemetry.IsEnabled
                ? DispatchTelemetry.SendCommand(invoker, _services, command, ct)
                : invoker(_services, command, ct);
        throw NoHandler("command", command.GetType());
    }

    /// <inheritdoc/>
    public ValueTask<Result> Send(ICommand command, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(command);
        if (Find(s_voidCommands, s_derivedVoidCommands, command.GetType())
            is Func<IServiceProvider, ICommand, CancellationToken, ValueTask<Result>> invoker)
            return DispatchTelemetry.IsEnabled
                ? DispatchTelemetry.SendCommand(invoker, _services, command, ct)
                : invoker(_services, command, ct);
        throw NoHandler("command", command.GetType());
    }

    /// <inheritdoc/>
    public ValueTask<Result<TResult>> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (Find(s_queries, s_derivedQueries, query.GetType())
            is Func<IServiceProvider, IQuery<TResult>, CancellationToken, ValueTask<Result<TResult>>> invoker)
            return DispatchTelemetry.IsEnabled
                ? DispatchTelemetry.SendQuery(invoker, _services, query, ct)
                : invoker(_services, query, ct);
        throw NoHandler("query", query.GetType());
    }

    /// <inheritdoc/>
    public ValueTask<Result<IAsyncEnumerable<TResult>>> CreateStream<TResult>(IStreamQuery<TResult> query, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (Find(s_streamQueries, s_derivedStreamQueries, query.GetType())
            is Func<IServiceProvider, IStreamQuery<TResult>, CancellationToken, ValueTask<Result<IAsyncEnumerable<TResult>>>> invoker)
            return DispatchTelemetry.IsEnabled
                ? DispatchTelemetry.CreateStream(invoker, _services, query, ct)
                : invoker(_services, query, ct);
        throw NoHandler("stream query", query.GetType());
    }

    /// <inheritdoc/>
    public ValueTask Publish<TNotification>(TNotification notification, CancellationToken ct = default)
        where TNotification : INotification
    {
        if (notification is null)
            throw new ArgumentNullException(nameof(notification));

        // IPublisher is registered as this dispatcher, so resolve the concrete publisher
        // chosen by VitreousOptions by type to avoid calling ourselves.
        IPublisher publisher = _parallelPublish
            ? _services.GetRequiredService<ParallelPublisher>()
            : _services.GetRequiredService<SequentialPublisher>();

        // Dispatch on the runtime type, like Send: a notification held as INotification or
        // as a base type still reaches the handlers of its concrete type, or of its nearest
        // base type that has handlers. With neither, it is published as TNotification.
        // Value types can't be derived from (and GetType() would box them), so they skip this.
        if (!typeof(TNotification).IsValueType
            && notification.GetType() != typeof(TNotification)
            && Find(s_notifications, s_derivedNotifications, notification.GetType())
                is Func<IPublisher, INotification, CancellationToken, ValueTask> invoker)
            return invoker(publisher, notification, ct);

        return publisher.Publish(notification, ct);
    }

    private static Delegate? Find(
        FrozenDictionary<Type, Delegate> map,
        ConcurrentDictionary<Type, Delegate?> derived,
        Type messageType)
    {
        // Exact type first, so a derived message with its own handler always gets it.
        if (map.TryGetValue(messageType, out var invoker))
            return invoker;

        return derived.GetOrAdd(messageType, static (type, m) =>
        {
            for (var t = type.BaseType; t is not null; t = t.BaseType)
            {
                if (m.TryGetValue(t, out var baseInvoker))
                    return baseInvoker;
            }
            return null;
        }, map);
    }

    private static InvalidOperationException NoHandler(string kind, Type messageType) =>
        new($"No handler registered for {kind} '{messageType.Name}'.");

    private static ValueTask<Result<TResult>> ExecuteCommand<TCommand, TResult>(
        IServiceProvider services, TCommand command, CancellationToken ct)
        where TCommand : ICommand<TResult>
    {
        var handler = services.GetRequiredService<ICommandHandler<TCommand, TResult>>();
        var behaviors = services.GetServices<IPipelineBehavior<TCommand, TResult>>();
        // No behaviors: call the handler directly, without allocating a delegate for it.
        if (behaviors is ICollection<IPipelineBehavior<TCommand, TResult>> \{ Count: 0 })
            return handler.Handle(command, ct);
        MessageHandlerDelegate<TCommand, TResult> terminal = handler.Handle;
        return PipelineExecutor.Execute(command, terminal, behaviors, ct);
    }

    private static ValueTask<Result> ExecuteVoidCommand<TCommand>(
        IServiceProvider services, TCommand command, CancellationToken ct)
        where TCommand : ICommand
    {
        var handler = services.GetRequiredService<ICommandHandler<TCommand>>();
        var behaviors = services.GetServices<IPipelineBehavior<TCommand, Unit>>();
        // No behaviors: call the handler directly, without allocating a delegate for it.
        if (behaviors is ICollection<IPipelineBehavior<TCommand, Unit>> \{ Count: 0 })
            return handler.Handle(command, ct);
        CommandHandlerDelegate<TCommand> terminal = handler.Handle;
        return PipelineExecutor.ExecuteVoid(command, terminal, behaviors, ct);
    }

    private static ValueTask<Result<TResult>> ExecuteQuery<TQuery, TResult>(
        IServiceProvider services, TQuery query, CancellationToken ct)
        where TQuery : IQuery<TResult>
    {
        var handler = services.GetRequiredService<IQueryHandler<TQuery, TResult>>();
        var behaviors = services.GetServices<IPipelineBehavior<TQuery, TResult>>();
        // No behaviors: call the handler directly, without allocating a delegate for it.
        if (behaviors is ICollection<IPipelineBehavior<TQuery, TResult>> \{ Count: 0 })
            return handler.Handle(query, ct);
        MessageHandlerDelegate<TQuery, TResult> terminal = handler.Handle;
        return PipelineExecutor.Execute(query, terminal, behaviors, ct);
    }

    private static ValueTask<Result<IAsyncEnumerable<TResult>>> ExecuteStreamQuery<TQuery, TResult>(
        IServiceProvider services, TQuery query, CancellationToken ct)
        where TQuery : IStreamQuery<TResult>
    {
        var handler = services.GetRequiredService<IStreamQueryHandler<TQuery, TResult>>();
        var behaviors = services.GetServices<IStreamPipelineBehavior<TQuery, TResult>>();
        // No behaviors: call the handler directly, without allocating a delegate for it.
        if (behaviors is ICollection<IStreamPipelineBehavior<TQuery, TResult>> \{ Count: 0 })
            return handler.Handle(query, ct);
        StreamQueryHandlerDelegate<TQuery, TResult> terminal = handler.Handle;
        return PipelineExecutor.ExecuteStream(query, terminal, behaviors, ct);
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\Vitreous\src\obj\GX\Vitreous.SourceGeneration\Vitreous.SourceGeneration.VitreousGenerator\VitreousServiceCollectionExtensions.g.cs" label="VitreousServiceCollectionExtensions.g.cs" >
```csharp showLineNumbers 
// <auto-generated/>
#nullable enable

using System;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Vitreous.Abstractions;

namespace Vitreous;

/// <summary>
/// Source-generated extension method that registers all Vitreous handlers
/// discovered at compile time — no runtime assembly scanning.
/// </summary>
internal static class VitreousGeneratedServiceCollectionExtensions
{
    /// <summary>
    /// Registers all source-generated Vitreous handlers and the concrete dispatcher.
    /// Call this after <c>AddVitreous()</c>.
    /// </summary>
    public static IServiceCollection AddVitreousHandlers(
        this IServiceCollection services,
        Action<VitreousOptions>? configure = null)
    {
        var options = new VitreousOptions();
        configure?.Invoke(options);
        services.AddVitreousGenerated(options);

        var lifetime = options.DefaultHandlerLifetime;

        services.TryAdd(new ServiceDescriptor(typeof(ICommandHandler<CreateOrderCommand, string>), typeof(CreateOrderHandler), lifetime));

        // Replace reflection-based fallbacks with the source-generated dispatcher
        // Unless handlers are singletons they must be resolved from the request scope,
        // so the dispatcher is scoped too.
        var dispatcherLifetime = lifetime == ServiceLifetime.Singleton ? ServiceLifetime.Singleton : ServiceLifetime.Scoped;
        services.RemoveAll<ISender>();
        services.RemoveAll<IPublisher>();
        services.Add(new ServiceDescriptor(typeof(VitreousDispatcher), typeof(VitreousDispatcher), dispatcherLifetime));
        services.Add(new ServiceDescriptor(typeof(ISender), static sp => sp.GetRequiredService<VitreousDispatcher>(), dispatcherLifetime));
        services.Add(new ServiceDescriptor(typeof(IPublisher), static sp => sp.GetRequiredService<VitreousDispatcher>(), dispatcherLifetime));

        return services;
    }
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project Vitreous ](/sources/Vitreous.zip)

:::


### Share Vitreous 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous&quote=Vitreous" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous&text=Vitreous:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous&title=Vitreous" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous&title=Vitreous&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FVitreous" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/Vitreous

<SameCategory />

