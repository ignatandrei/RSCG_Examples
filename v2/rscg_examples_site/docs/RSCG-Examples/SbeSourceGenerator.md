---
sidebar_position: 3180
title: 318 - SbeSourceGenerator
description: Generating FIX Simple Binary Encoding message types from XML schemas
slug: /SbeSourceGenerator
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveSerializer.mdx';

# SbeSourceGenerator  by Pedro Sakuma


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/SbeSourceGenerator?label=SbeSourceGenerator)](https://www.nuget.org/packages/SbeSourceGenerator/)
[![GitHub last commit](https://img.shields.io/github/last-commit/pedrosakuma/SbeSourceGenerator?label=updated)](https://github.com/pedrosakuma/SbeSourceGenerator)
![GitHub Repo stars](https://img.shields.io/github/stars/pedrosakuma/SbeSourceGenerator?style=social)

## Details

### Info
:::info

Name: **SbeSourceGenerator**

Roslyn source generator that produces strongly typed code for Simple Binary Encoding (SBE) schemas.

Author: Pedro Sakuma

NuGet: 
*https://www.nuget.org/packages/SbeSourceGenerator/*   


You can find more details at https://github.com/pedrosakuma/SbeSourceGenerator

Source: https://github.com/pedrosakuma/SbeSourceGenerator

:::

### Author
:::note
Pedro Sakuma 
![Alt text](https://github.com/pedrosakuma.png)
:::

## Original Readme
:::note

### SBE Code Generator for C#

[![CI](https://github.com/pedrosakuma/SbeSourceGenerator/actions/workflows/ci.yml/badge.svg)](https://github.com/pedrosakuma/SbeSourceGenerator/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/SbeSourceGenerator.svg)](https://www.nuget.org/packages/SbeSourceGenerator/)
[![NuGet Downloads](https://img.shields.io/nuget/dt/SbeSourceGenerator.svg)](https://www.nuget.org/packages/SbeSourceGenerator/)

A Roslyn-based source generator that converts FIX Simple Binary Encoding (SBE) XML schemas into efficient, type-safe C# code.

###### Features

- All SBE primitive types (int8–int64, uint8–uint64, float, double, char)
- Message encoding/decoding with proper field layout
- Optional fields with null value semantics
- Composite types (nested composites, `<ref>` elements)
- Enumerations and bit sets (flag enums) with `Has(flag)` / `Is{Flag}()` extension helpers
- Repeating groups with nested groups (unlimited depth, ancestor context callbacks with `in`)
- `foreach`-style zero-allocation enumerator on simple top-level groups (v1.5.0)
- Variable-length data (varData) with configurable length prefix (uint8/uint16/uint32)
- Constant fields in messages, composites, and groups
- Derived numeric constants (`MinValue`/`MaxValue` on type wrappers; `Decimals`/`Multiplier`/`MultiplierDecimal`/`Divisor` on decimal composites)
- Allocation-free formatting via `ISpanFormattable` on char types and decimal composites; `AsTrimmedSpan()` on InlineArray char types
- Static header parsing helpers (`TryReadTemplateId` / `TryReadHeader`) on the message header composite
- Automatic and explicit field offset calculation
- Byte order handling (little-endian native, big-endian with `readonly` property-based conversion)
- Schema versioning (`sinceVersion`, `deprecated` on fields, enums, sets, data) with per-message `{Msg}VersionMap` for `blockLength → version` lookup
- Schema evolution forward/backward compatibility via `TryReadBlock<T>`
- Cross-schema coexistence (multiple schemas with isolated namespaces)
- Custom `headerType` support
- `characterEncoding` attribute (UTF-8, Latin1)
- Explicit `blockLength` on messages
- Validation constraints (min/max ranges)
- Zero-cost `SbeDispatcher` + `ISbeMessageHandler` for devirtualized message routing
- Declarative semantic-type registry mapping `semanticType="…"` → typed `{Field}Value` accessors (built-in FIX converters: `UTCTimestamp{Nanos,Micros,Millis}`, `UTCDateOnly`, `LocalMktDate`, `MonthYear`, `Boolean`; user-extensible via `[assembly: SbeSemanticType(...)]`)
- Generated dispatcher, handler interface, version maps, data readers, and validation classes are emitted as `partial` for safe consumer extension (typed accessors should prefer the semantic registry)
- Comprehensive build-time diagnostics (SBE001–SBE018)

###### What's New in v1.5.0

```csharp
// #156: foreach-style enumerator for top-level simple groups — zero alloc, no closure capture
if (OrderBookData.TryParse(buffer, out var reader))
{
    foreach (ref readonly var bid in reader.Bids) Process(in bid);
    foreach (ref readonly var ask in reader.Asks) Process(in ask);
}
```

Independent per-group views — out-of-order access, early `break`, and repeated iteration are all safe (no shared cursor). Emitted only when all top-level groups are simple (no nested groups, no group-level varData); otherwise `ReadGroups` remains the only API.

###### What's New in v1.4.0

```csharp
// #155: AsTrimmedSpan — like AsSpan but strips trailing space/null padding (FIX convention) without allocating.
ReadOnlySpan<byte> sym = msg.Symbol.AsTrimmedSpan();
if (sym.SequenceEqual("PETR4"u8)) \{ /* ... */ }

// #153: ISpanFormattable on char types and decimal composites — allocation-free formatting
Span<char> dest = stackalloc char[32];
msg.Price.TryFormat(dest, out int written, default, CultureInfo.InvariantCulture);

// #156 (helpers): single source of truth for header layout
if (MessageHeader.TryReadHeader(buffer, out var blockLength, out var templateId, out var schemaId, out var version))
{
    // dispatch without hardcoding offsets
}
```

###### What's New in v1.2.0

Four additive consumer-ergonomics features — all emit-time only, zero impact on the encode/decode hot path:

```csharp
// #144: inlinable bit-test helpers on [Flags] sets
if (order.Flags.IsOddLot() && order.Flags.Has(TradingFlags.PreMarket | TradingFlags.AfterHours)) \{ ... }

// #145: derived constants on decimal composites
decimal price = mantissa * Price.MultiplierDecimal;          // single source of truth for scale
string formatted = price.ToString($"F{Price.Decimals}");

// #146: blockLength → version lookup for evolved messages
if (EvolvingOrderVersionMap.TryGetVersion(header.BlockLength, out int version)) \{ ... }

// #147: zero-cost devirtualized dispatch (struct handler is JIT-specialized)
struct MyHandler : ISbeMessageHandler {
    public void OnTrade(in TradeDataReader r, int blockLength, int version) \{ /* hot path */ }
    /* ... OnXxx for each message ... */
    public void OnUnknownMessage(int templateId, int blockLength, int version, ReadOnlySpan<byte> payload) \{ }
}
var handler = new MyHandler();
SbeDispatcher.Dispatch(buffer, ref handler);
```

See the [v1.2.0 entry in CHANGELOG.md](https://github.com/pedrosakuma/SbeSourceGenerator/CHANGELOG.md) for the full list.

###### What's New in v1.0.0

**Zero-copy `MessageDataReader`** — `TryParse` returns a lightweight ref struct that holds a reference directly into the buffer. Access fields via `reader.Data` (zero-copy `ref readonly`), iterate top-level groups via `foreach` (since v1.5.0, no closure alloc), read top-level varData via direct properties (since v1.6.0, zero alloc) or `reader.ReadGroups(...)`, and recover the raw wire bytes via `reader.Buffer` / `reader.Block` (since v1.3.0) for replay/forwarding scenarios.

```csharp
if (CarData.TryParse(buffer, out var car))
{
    Console.WriteLine(car.Data.SerialNumber);  // zero-copy field access

    // v1.5.0: foreach-style enumerators on simple top-level groups (zero alloc, no closures).
    foreach (ref readonly var fuel in car.FuelFigures) \{ /* ... */ }

    // v1.6.0: direct properties for top-level varData (zero alloc, no callback).
    var manufacturer = car.Manufacturer.VarData; // ReadOnlySpan<byte>

    // For groups with nested groups or group-level varData, ReadGroups remains:
    car.ReadGroups(
        (in FuelFiguresData fuel) => \{ /* ... */ },
        (in PerformanceFiguresData perf, AccelerationData.AccelerationHandler onAccel) => \{ /* ... */ });
    Console.WriteLine($"Total bytes: {car.BytesConsumed}");
}
```

> **Migrating from v0.9.x?** See the [migration guide in CHANGELOG.md](https://github.com/pedrosakuma/SbeSourceGenerator/CHANGELOG.md#100---2026-04-10).

###### Quick Start

######### 1. Install

Install the NuGet package:

```bash
dotnet add package SbeSourceGenerator
```

Or add it directly to your `.csproj`:

```xml
<ItemGroup>
  <PackageReference Include="SbeSourceGenerator" Version="1.0.2" />
</ItemGroup>
```

> **For local development**, use a project reference instead:
> ```xml
> <ItemGroup>
>   <ProjectReference Include="..\SbeCodeGenerator\SbeSourceGenerator.csproj" 
>                     OutputItemType="Analyzer" 
>                     ReferenceOutputAssembly="false" />
> </ItemGroup>
> ```

######### 2. Add Your Schema

Add your SBE XML schema as an additional file:

```xml
<ItemGroup>
  <AdditionalFiles Include="your-schema.xml" />
</ItemGroup>
```

######### 3. Build

Build your project. The generator will automatically create C# types from your schema.

######### 4. Use Generated Code

**Simple Messages:**
```csharp
// Create and encode a simple message
var trade = new TradeData
{
    TradeId = 123456,
    Price = 9950,
    Quantity = 100,
    Side = Side.Buy
};

// Encode to binary format
byte[] buffer = new byte[TradeData.MESSAGE_SIZE];
if (trade.TryEncode(buffer, out int bytesWritten))
{
    // Send via network
    await socket.SendAsync(buffer.AsMemory(0, bytesWritten));
}

// Decode from binary format
if (TradeData.TryParse(receivedBuffer, out var reader))
{
    Console.WriteLine($"Trade: {reader.Data.TradeId}, Price: {reader.Data.Price}");
}
```

**Messages with Repeating Groups (Span-Based API):**
```csharp
// Create message with groups
var orderBook = new OrderBookData \{ InstrumentId = 42 };
var bids = new[] {
    new BidsData \{ Price = 1000, Quantity = 100 },
    new BidsData \{ Price = 1010, Quantity = 101 }
};
var asks = new[] {
    new AsksData \{ Price = 2000, Quantity = 200 }
};

// Encode with comprehensive TryEncode - enforces correct schema order
Span<byte> buffer = stackalloc byte[1024];
bool success = OrderBookData.TryEncode(
    orderBook,
    buffer,
    bids,  // Groups/varData in schema-defined order
    asks,  // Compiler ensures correct parameter order
    out int bytesWritten
);

// Decode with groups — zero-copy via MessageDataReader
if (OrderBookData.TryParse(buffer, out var reader))
{
    Console.WriteLine($"Instrument: {reader.Data.InstrumentId}");

    // v1.5.0: foreach for simple top-level groups — no closure alloc, supports break.
    foreach (ref readonly var bid in reader.Bids) Console.WriteLine($"Bid: {bid.Price}");
    foreach (ref readonly var ask in reader.Asks) Console.WriteLine($"Ask: {ask.Price}");

    // ReadGroups still works (and is required for nested groups / group-level varData):
    // reader.ReadGroups(
    //     (in BidsData bid) => Console.WriteLine($"Bid: {bid.Price}"),
    //     (in AsksData ask) => Console.WriteLine($"Ask: {ask.Price}")
    // );
}
```

**Messages with Repeating Groups (Zero-Allocation Callback API):**
```csharp
// For high-performance scenarios: use callbacks to avoid array allocations
var orderBook = new OrderBookData \{ InstrumentId = 42 };

Span<byte> buffer = stackalloc byte[1024];
bool success = OrderBookData.TryEncode(
    orderBook,
    buffer,
    bidCount: 3,
    bidsEncoder: (int index, ref BidsData item) => {
        // Populate item from your data source without allocations
        item.Price = GetBidPrice(index);
        item.Quantity = GetBidQuantity(index);
    },
    askCount: 2,
    asksEncoder: (int index, ref AsksData item) => {
        item.Price = GetAskPrice(index);
        item.Quantity = GetAskQuantity(index);
    },
    out int bytesWritten
);
```

**Messages with Variable-Length Data (Span-Based API):**
```csharp
// Encode message with varData
var order = new NewOrderData \{ OrderId = 123, Price = 9950 };
var symbolBytes = Encoding.UTF8.GetBytes("AAPL");

Span<byte> buffer = stackalloc byte[512];
bool success = NewOrderData.TryEncode(
    order,
    buffer,
    symbolBytes,  // VarData in schema-defined order
    out int bytesWritten
);

// Decode varData — zero-copy via MessageDataReader
if (NewOrderData.TryParse(buffer, out var reader))
{
    Console.WriteLine($"Order: {reader.Data.OrderId}");
    reader.ReadGroups(
        symbol => {
            var text = Encoding.UTF8.GetString(symbol.VarData.Slice(0, symbol.Length));
            Console.WriteLine($"Symbol: {text}");
        }
    );
}
```

###### Example Schema

```xml
<?xml version="1.0" encoding="UTF-8"?>
<sbe:messageSchema xmlns:sbe="http://fixprotocol.io/2016/sbe"
                   package="trading_messages"
                   id="1"
                   version="0"
                   semanticVersion="1.0"
                   description="Trading messages"
                   byteOrder="littleEndian">
    <types>
        <composite name="MessageHeader">
            <type name="blockLength" primitiveType="uint16"/>
            <type name="templateId" primitiveType="uint16"/>
            <type name="schemaId" primitiveType="uint16"/>
            <type name="version" primitiveType="uint16"/>
        </composite>

        <type name="TradeId" primitiveType="int64"/>
        <type name="Price" primitiveType="int64"/>

        <enum name="Side" encodingType="uint8">
            <validValue name="Buy">0</validValue>
            <validValue name="Sell">1</validValue>
        </enum>
    </types>

    <sbe:message name="Trade" id="1" description="Trade message">
        <field name="tradeId" id="1" type="TradeId"/>
        <field name="price" id="2" type="Price"/>
        <field name="quantity" id="3" type="int64"/>
        <field name="side" id="4" type="Side"/>
    </sbe:message>
</sbe:messageSchema>
```

###### Generated Code

The generator creates:

- **Enums**: C# enums for SBE enum types
- **Sets**: C# flag enums for SBE set types
- **Composites**: C# structs for composite types
- **Types**: Type aliases and wrappers
- **Messages**: C# structs for SBE messages
- **Groups**: Nested structs for repeating groups

All generated types use `[StructLayout(LayoutKind.Explicit)]` with `[FieldOffset]` attributes for efficient binary serialization.

###### Architecture

```
SBESourceGenerator (Orchestrator)
    │
    ├── TypesCodeGenerator
    │   ├── Enums
    │   ├── Sets
    │   ├── Composites
    │   └── Types
    │
    ├── MessagesCodeGenerator
    │   └── Messages with Groups, parsing helpers, and {Msg}VersionMap
    │
    ├── DispatcherGenerator
    │   ├── ISbeMessageHandler (per-schema interface)
    │   └── SbeDispatcher (struct-generic zero-cost dispatch)
    │
    └── UtilitiesCodeGenerator
        ├── SpanReader
        └── SpanWriter
```

See [ARCHITECTURE_DIAGRAMS.md](https://github.com/pedrosakuma/SbeSourceGenerator/docs/ARCHITECTURE_DIAGRAMS.md) for detailed architecture diagrams.

###### Diagnostics

The generator provides comprehensive diagnostics:

| Code | Severity | Description |
|------|----------|-------------|
| SBE001 | Error | Invalid integer attribute value |
| SBE002 | Error | Missing required attribute |
| SBE003 | Error | Invalid enum flag value |
| SBE004 | Error | Malformed schema |
| SBE005 | Warning | Unsupported construct |
| SBE006 | Error | Invalid type length |
| SBE007 | Info | Big-endian schema with conditional byte swap |
| SBE008 | Error | Unresolved type reference |
| SBE009 | Warning | Invalid numeric constraint |
| SBE010 | Warning | Unknown primitive type fallback |
| SBE011 | Error | Set choice bit position exceeds encoding width |
| SBE012 | Warning | Invalid SbeAssumeHostEndianness value |
| SBE013 | Warning | Duplicate type name |
| SBE014 | Warning | sinceVersion exceeds schema version |
| SBE015 | Warning | Duplicate generated source hintName suppressed |
| SBE016 | Error | Semantic converter wire-type mismatch |
| SBE017 | Error | Semantic converter does not implement `ISbeSemanticConverter<,>` |
| SBE018 | Warning | Semantic accessor name collision |

See [Diagnostics README](https://github.com/pedrosakuma/SbeSourceGenerator/src/SbeCodeGenerator/Diagnostics/README.md) for details.

###### Testing

######### Run Unit Tests

```bash
dotnet test tests/SbeCodeGenerator.Tests/
```

######### Run Integration Tests

```bash
dotnet test tests/SbeCodeGenerator.IntegrationTests/
```

######### All Tests

```bash
dotnet test
```

###### Documentation

- **[Full Documentation Index](https://github.com/pedrosakuma/SbeSourceGenerator/docs/README.md)** - All feature guides, architecture docs, and operational guides in one place
- **[Changelog](https://github.com/pedrosakuma/SbeSourceGenerator/CHANGELOG.md)** - Version history and release notes
- **[Contributing](https://github.com/pedrosakuma/SbeSourceGenerator/CONTRIBUTING.md)** - Development setup and guidelines
- **[Architecture Diagrams](https://github.com/pedrosakuma/SbeSourceGenerator/docs/ARCHITECTURE_DIAGRAMS.md)** - System architecture
- **[Testing Guide](https://github.com/pedrosakuma/SbeSourceGenerator/docs/TESTING_GUIDE.md)** - How to test the generator
- **[CI/CD Pipeline](https://github.com/pedrosakuma/SbeSourceGenerator/docs/CICD_PIPELINE.md)** - CI/CD configuration and NuGet publishing

###### Project Structure

```
SbeSourceGenerator/
├── src/
│   └── SbeCodeGenerator/          ### Source generator implementation
│       ├── Diagnostics/          ### Diagnostic descriptors
│       ├── Generators/           ### Code generators
│       │   ├── Fields/          ### Field generators
│       │   └── Types/           ### Type generators
│       ├── Helpers/             ### Helper utilities
│       └── Schema/              ### DTOs and parsing
├── tests/
│   ├── SbeCodeGenerator.Tests/       ### Unit tests
│   └── SbeCodeGenerator.IntegrationTests/  ### Integration tests
├── examples/                     ### Example applications
│   ├── SbeBinanceConsole/       ### Binance market data processing
│   └── HighPerformanceMarketData/ ### High-performance SBE patterns
├── benchmarks/                   ### BenchmarkDotNet performance benchmarks
├── profiling/                    ### Profiling tools and scripts
└── docs/                        ### Documentation files
```

###### Examples

The repository includes several example projects in the `examples/` folder:

1. **SbeBinanceConsole** - Binance market data processing with live dashboard
2. **HighPerformanceMarketData** - High-performance SBE message processing patterns

###### Performance

The generated code is designed for high performance:

- Zero-copy deserialization via `MessageDataReader` ref struct (`reader.Data` is `ref readonly` into buffer)
- Zero-copy `ReadBlockRef<T>` for advanced SpanReader usage
- `ReadGroups` with `in` delegate callbacks (no struct copies)
- `readonly` property getters to prevent defensive copies
- Struct-based value types (no heap allocations)
- Explicit memory layout for cache efficiency
- Blittable types for P/Invoke scenarios

**Benchmark Infrastructure**: Benchmarks using BenchmarkDotNet are available in the `benchmarks/` directory.

###### Compliance

The generator implements the FIX SBE 1.0 specification, including all core encoding types, repeating groups (with nesting), variable-length data, schema versioning, and field presence modes. See [Changelog](https://github.com/pedrosakuma/SbeSourceGenerator/CHANGELOG.md) for version history.

###### Contributing

Contributions are welcome! See [CONTRIBUTING.md](https://github.com/pedrosakuma/SbeSourceGenerator/CONTRIBUTING.md) for guidelines.

######### Development Setup

1. Clone the repository
2. Open `SbeCodeGenerator.sln` in Visual Studio 2022+ or VS Code
3. Build the solution: `dotnet build`
4. Run tests: `dotnet test`

###### Requirements

- .NET SDK 9.0+ (for building examples and tests)
- The generator itself targets **netstandard2.0** and works with any compatible runtime
- Roslyn Source Generators support (Visual Studio 2022+, .NET SDK 6.0+)

###### References

- [FIX Simple Binary Encoding (SBE) Standard](https://www.fixtrading.org/standards/sbe/)
- [SBE GitHub Repository](https://github.com/FIXTradingCommunity/fix-simple-binary-encoding)
- [Real Logic SBE Implementation](https://github.com/real-logic/simple-binary-encoding)

###### License

See [LICENSE.txt](https://github.com/pedrosakuma/SbeSourceGenerator/LICENSE.txt) for license information.

###### Support

For questions, issues, or feature requests:
- Open an issue on GitHub
- Check existing documentation
- Review example projects

---

**Version**: 1.0.2 (see [Changelog](https://github.com/pedrosakuma/SbeSourceGenerator/CHANGELOG.md))


:::

### About
:::note

Generating FIX Simple Binary Encoding message types from XML schemas


Zero-copy binary encoding and decoding


High-performance market-data and trading protocols


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **SbeSourceGenerator**
```xml showLineNumbers {20}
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
    <AdditionalFiles Include="Schemas/*.xml" />
  </ItemGroup>

  <ItemGroup>
    <PackageReference Include="SbeSourceGenerator" Version="1.8.0">
      <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
      <PrivateAssets>all</PrivateAssets>
    </PackageReference>
  </ItemGroup>

</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\Program.cs" label="Program.cs" >

  This is the use of **SbeSourceGenerator** in *Program.cs*

```csharp showLineNumbers 
using SbeDemo.V0;

var trade = new TradeData
{
    TradeId = 42,
    Price = 100_00,
    Quantity = 25
};

byte[] buffer = new byte[TradeData.MESSAGE_SIZE];

if (trade.TryEncode(buffer, out int bytesWritten))
{
    Console.WriteLine($"Encoded {bytesWritten} bytes");
}

if (TradeData.TryParse(buffer, out var reader))
{
    Console.WriteLine(
        $"Trade {reader.Data.TradeId.Value}: {reader.Data.Quantity.Value} @ {reader.Data.Price.Value}");
}

```
  </TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\Schemas\trade.xml" label="trade.xml" >

  This is the use of **SbeSourceGenerator** in *trade.xml*

```csharp showLineNumbers 
<?xml version="1.0" encoding="UTF-8"?>
<sbe:messageSchema xmlns:sbe="http://fixprotocol.io/2016/sbe"
                   package="SbeDemo"
                   id="1"
                   version="0"
                   semanticVersion="1.0"
                   description="Simple trade schema"
                   byteOrder="littleEndian">
  <types>
    <composite name="MessageHeader">
      <type name="blockLength" primitiveType="uint16"/>
      <type name="templateId" primitiveType="uint16"/>
      <type name="schemaId" primitiveType="uint16"/>
      <type name="version" primitiveType="uint16"/>
    </composite>

    <type name="TradeId" primitiveType="int64"/>
    <type name="Price" primitiveType="int64"/>
    <type name="Quantity" primitiveType="int64"/>
  </types>

  <sbe:message name="Trade" id="1" description="Trade execution">
    <field name="tradeId" id="1" type="TradeId"/>
    <field name="price" id="2" type="Price"/>
    <field name="quantity" id="3" type="Quantity"/>
  </sbe:message>
</sbe:messageSchema>

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\SbeSourceGenerator.Runtime.SemanticTypes.g.cs" label="SbeSourceGenerator.Runtime.SemanticTypes.g.cs" >
```csharp showLineNumbers 
// <auto-generated />
// Issue #166: declarative semantic-type registry runtime types.
// This file is emitted by SbeSourceGenerator into every consumer compilation.
// Requires C# 11 / .NET 7+ (uses static abstract interface members).
#nullable enable
namespace SbeSourceGenerator.Runtime
{
    using System;

    /// <summary>
    /// Registers a converter that produces a typed accessor (e.g. <see cref="DateTime"/>,
    /// <see cref="DateOnly"/>) alongside the raw wire accessor for any field whose
    /// schema <c>semanticType</c> attribute equals <see cref="SemanticType"/>. The generator
    /// auto-registers a built-in set (UTCTimestamp variants, UTCDateOnly, LocalMktDate,
    /// UTCTimeOnly, MonthYear); user registrations override built-ins for the same key.
    /// </summary>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
    internal sealed class SbeSemanticTypeAttribute : Attribute
    {
        public string SemanticType \{ get; }
        public Type Converter \{ get; }
        public SbeSemanticTypeAttribute(string semanticType, Type converter)
        {
            SemanticType = semanticType;
            Converter = converter;
        }
    }

    /// <summary>
    /// Implement on a <c>static</c> class to register a typed accessor for an SBE wire primitive.
    /// The generator inspects the <c>TWire</c> generic argument to validate it matches the field's
    /// primitive type (mismatch → SBE016 error).
    /// </summary>
    internal interface ISbeSemanticConverter<TWire, TSemantic> where TWire : unmanaged
    {
        static abstract TSemantic FromWire(TWire wire);
        static abstract TWire ToWire(TSemantic semantic);
    }

    // -------- Built-in converters --------
    // Naming mirrors common FIX semanticType values. Generated code calls these as
    // concrete static methods (no virtual dispatch, AOT-friendly).

    internal static class UtcTimestampNanosConverter
    {
        // DateTime ticks are 100ns. Nanosecond inputs are truncated to the nearest 100ns boundary.
        public static DateTime FromWire(ulong wire) =>
            new DateTime(DateTime.UnixEpoch.Ticks + (long)(wire / 100UL), DateTimeKind.Utc);
        public static ulong ToWire(DateTime semantic) =>
            (ulong)((semantic.ToUniversalTime().Ticks - DateTime.UnixEpoch.Ticks) * 100L);
    }

    internal static class UtcTimestampMicrosConverter
    {
        public static DateTime FromWire(ulong wire) =>
            new DateTime(DateTime.UnixEpoch.Ticks + (long)(wire * 10UL), DateTimeKind.Utc);
        public static ulong ToWire(DateTime semantic) =>
            (ulong)((semantic.ToUniversalTime().Ticks - DateTime.UnixEpoch.Ticks) / 10L);
    }

    internal static class UtcTimestampMillisConverter
    {
        public static DateTime FromWire(ulong wire) =>
            DateTime.UnixEpoch.AddMilliseconds(wire);
        public static ulong ToWire(DateTime semantic) =>
            (ulong)(semantic.ToUniversalTime() - DateTime.UnixEpoch).TotalMilliseconds;
    }

    internal static class UtcTimestampSecondsConverter
    {
        public static DateTime FromWire(ulong wire) =>
            DateTime.UnixEpoch.AddSeconds(wire);
        public static ulong ToWire(DateTime semantic) =>
            (ulong)(semantic.ToUniversalTime() - DateTime.UnixEpoch).TotalSeconds;
    }

    internal static class UtcDateOnlyConverter
    {
        private static readonly DateOnly Epoch = new DateOnly(1970, 1, 1);
        public static DateOnly FromWire(ushort wire) => Epoch.AddDays(wire);
        public static ushort ToWire(DateOnly semantic) => checked((ushort)(semantic.DayNumber - Epoch.DayNumber));
    }

    internal static class LocalMktDateConverter
    {
        private static readonly DateOnly Epoch = new DateOnly(1970, 1, 1);
        public static DateOnly FromWire(ushort wire) => Epoch.AddDays(wire);
        public static ushort ToWire(DateOnly semantic) => checked((ushort)(semantic.DayNumber - Epoch.DayNumber));
    }

    internal static class UtcTimeOnlyNanosConverter
    {
        public static TimeOnly FromWire(ulong wire) => new TimeOnly((long)(wire / 100UL));
        public static ulong ToWire(TimeOnly semantic) => (ulong)(semantic.Ticks * 100L);
    }

    internal static class MonthYearConverter
    {
        public static (int Year, int Month) FromWire(uint wire) => ((int)(wire / 100u), (int)(wire % 100u));
        public static uint ToWire((int Year, int Month) semantic) => checked((uint)(semantic.Year * 100 + semantic.Month));
    }
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\SbeDemo.V0\Runtime\SpanReader.cs" label="SpanReader.cs" >
```csharp showLineNumbers 
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SbeDemo.V0.Runtime
{
    /// <summary>
    /// Delegate for custom parsing logic that can be passed to SpanReader.
    /// Useful for schema evolution and types that need version-specific parsing.
    /// </summary>
    /// <typeparam name="T">The type being parsed.</typeparam>
    /// <param name="buffer">The buffer to parse from.</param>
    /// <param name="value">When this method returns, contains the parsed value if successful.</param>
    /// <param name="bytesConsumed">When this method returns, contains the number of bytes consumed if successful.</param>
    /// <returns>True if parsing succeeded; otherwise, false.</returns>
    public delegate bool SpanParser<T>(ReadOnlySpan<byte> buffer, out T value, out int bytesConsumed);

    /// <summary>
    /// A ref struct that provides sequential reading of binary data from a ReadOnlySpan.
    /// Eliminates the need for manual offset management during parsing.
    /// </summary>
    /// <remarks>
    /// This is a stack-only type (ref struct) that cannot be used in async methods or stored as a field.
    /// It automatically advances the internal position as data is read, preventing offset calculation errors.
    /// 
    /// Supports extensibility through:
    /// - Custom parsing delegates for schema evolution
    /// - Flexible parsing patterns for non-blittable types
    /// </remarks>
    public ref struct SpanReader
    {
        private ReadOnlySpan<byte> _buffer;

        /// <summary>
        /// Creates a new SpanReader from the specified buffer.
        /// </summary>
        /// <param name="buffer">The buffer to read from.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SpanReader(ReadOnlySpan<byte> buffer)
        {
            _buffer = buffer;
        }

        /// <summary>
        /// Gets the remaining unread portion of the buffer.
        /// </summary>
        public readonly ReadOnlySpan<byte> Remaining
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _buffer;
        }

        /// <summary>
        /// Gets the number of bytes remaining to be read.
        /// </summary>
        public readonly int RemainingBytes
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _buffer.Length;
        }

        /// <summary>
        /// Checks if the specified number of bytes can be read from the buffer.
        /// </summary>
        /// <param name="count">Number of bytes to check.</param>
        /// <returns>True if count bytes are available; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool CanRead(int count) => _buffer.Length >= count;

        /// <summary>
        /// Attempts to read a blittable structure from the buffer and advances the reader position.
        /// </summary>
        /// <typeparam name="T">The type of structure to read. Must be a blittable type.</typeparam>
        /// <param name="value">When this method returns, contains the read value if successful; otherwise, the default value.</param>
        /// <returns>True if the structure was successfully read; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryRead<T>(out T value) where T : struct
        {
            int size = Unsafe.SizeOf<T>();
            if (_buffer.Length < size)
            {
                value = default;
                return false;
            }

            value = MemoryMarshal.Read<T>(_buffer);
            _buffer = _buffer.Slice(size);
            return true;
        }

        /// <summary>
        /// Attempts to read a block using the wire blockLength rather than sizeof(T).
        /// Advances by exactly blockLength bytes, handling zero-field structs (blockLength=0)
        /// and schema evolution (blockLength differs from sizeof(T)).
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryReadBlock<T>(int blockLength, out T value) where T : struct
        {
            value = default;
            if (blockLength <= 0)
                return true;
            if (_buffer.Length < blockLength)
                return false;
            int size = Unsafe.SizeOf<T>();
            if (blockLength >= size)
            {
                value = MemoryMarshal.Read<T>(_buffer);
            }
            else
            {
                // Partial read: copy available bytes into a zeroed struct (backward compat)
                Span<byte> temp = stackalloc byte[size];
                _buffer.Slice(0, blockLength).CopyTo(temp);
                value = MemoryMarshal.Read<T>(temp);
            }
            _buffer = _buffer.Slice(blockLength);
            return true;
        }

        /// <summary>
        /// Returns a readonly reference directly into the buffer (zero-copy).
        /// Advances by exactly blockLength bytes.
        /// Returns Unsafe.NullRef when blockLength is 0 or buffer is exhausted.
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public ref readonly T ReadBlockRef<T>(int blockLength) where T : struct
        {
            if (blockLength <= 0 || _buffer.Length < blockLength)
                return ref Unsafe.NullRef<T>();
            ref byte start = ref MemoryMarshal.GetReference(_buffer);
            _buffer = _buffer.Slice(blockLength);
            return ref Unsafe.As<byte, T>(ref start);
        }

        /// <summary>
        /// Attempts to read the specified number of bytes from the buffer and advances the reader position.
        /// </summary>
        /// <param name="count">Number of bytes to read.</param>
        /// <param name="bytes">When this method returns, contains the read bytes if successful; otherwise, an empty span.</param>
        /// <returns>True if the bytes were successfully read; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryReadBytes(int count, out ReadOnlySpan<byte> bytes)
        {
            if (_buffer.Length < count)
            {
                bytes = default;
                return false;
            }

            bytes = _buffer.Slice(0, count);
            _buffer = _buffer.Slice(count);
            return true;
        }

        /// <summary>
        /// Attempts to skip the specified number of bytes in the buffer.
        /// </summary>
        /// <param name="count">Number of bytes to skip.</param>
        /// <returns>True if the bytes were successfully skipped; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TrySkip(int count)
        {
            if (_buffer.Length < count)
                return false;

            _buffer = _buffer.Slice(count);
            return true;
        }

        /// <summary>
        /// Peeks at a value without advancing the reader position.
        /// </summary>
        /// <typeparam name="T">The type of structure to peek. Must be a blittable type.</typeparam>
        /// <param name="value">When this method returns, contains the peeked value if successful; otherwise, the default value.</param>
        /// <returns>True if the structure was successfully peeked; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool TryPeek<T>(out T value) where T : struct
        {
            int size = Unsafe.SizeOf<T>();
            if (_buffer.Length < size)
            {
                value = default;
                return false;
            }

            value = MemoryMarshal.Read<T>(_buffer);
            return true;
        }

        /// <summary>
        /// Peeks at the specified number of bytes without advancing the reader position.
        /// </summary>
        /// <param name="count">Number of bytes to peek.</param>
        /// <param name="bytes">When this method returns, contains the peeked bytes if successful; otherwise, an empty span.</param>
        /// <returns>True if the bytes were successfully peeked; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool TryPeekBytes(int count, out ReadOnlySpan<byte> bytes)
        {
            if (_buffer.Length < count)
            {
                bytes = default;
                return false;
            }

            bytes = _buffer.Slice(0, count);
            return true;
        }

        /// <summary>
        /// Resets the reader to the specified buffer position.
        /// </summary>
        /// <param name="buffer">The new buffer to read from.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset(ReadOnlySpan<byte> buffer)
        {
            _buffer = buffer;
        }

        /// <summary>
        /// Attempts to parse a value using a custom parser delegate and advances the reader position.
        /// Useful for schema evolution where parsing logic may vary by version.
        /// </summary>
        /// <typeparam name="T">The type to parse.</typeparam>
        /// <param name="parser">The custom parser delegate.</param>
        /// <param name="value">When this method returns, contains the parsed value if successful; otherwise, the default value.</param>
        /// <returns>True if parsing succeeded; otherwise, false.</returns>
        /// <remarks>
        /// This method enables type-specific parsing logic including:
        /// - Schema evolution handling (different parsing based on version)
        /// - Non-blittable type support
        /// </remarks>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryReadWith<T>(SpanParser<T> parser, out T value)
        {
            if (parser(_buffer, out value, out int bytesConsumed))
            {
                _buffer = _buffer.Slice(bytesConsumed);
                return true;
            }
            
            value = default!;
            return false;
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\SbeDemo.V0\Runtime\SpanWriter.cs" label="SpanWriter.cs" >
```csharp showLineNumbers 
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace SbeDemo.V0.Runtime
{
    /// <summary>
    /// Delegate for custom encoding logic that can be passed to SpanWriter.
    /// Enables type-specific encoding strategies for schema evolution and complex types.
    /// </summary>
    /// <typeparam name="T">The type being encoded.</typeparam>
    /// <param name="buffer">The buffer to write to.</param>
    /// <param name="value">The value to encode.</param>
    /// <param name="bytesWritten">When this method returns, contains the number of bytes written if successful.</param>
    /// <returns>True if encoding succeeded; otherwise, false.</returns>
    public delegate bool SpanEncoder<T>(Span<byte> buffer, T value, out int bytesWritten);

    /// <summary>
    /// A ref struct that provides sequential writing of binary data to a Span.
    /// Eliminates the need for manual offset management during encoding.
    /// Symmetric counterpart to SpanReader for encoding SBE messages.
    /// </summary>
    /// <remarks>
    /// This is a stack-only type (ref struct) that cannot be used in async methods or stored as a field.
    /// It automatically advances the internal position as data is written, preventing offset calculation errors.
    /// 
    /// Supports extensibility through:
    /// - Custom encoding delegates for schema evolution
    /// - Flexible encoding patterns for non-blittable types
    /// </remarks>
    public ref struct SpanWriter
    {
        private Span<byte> _buffer;
        private int _position;

        /// <summary>
        /// Creates a new SpanWriter from the specified buffer.
        /// </summary>
        /// <param name="buffer">The buffer to write to.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public SpanWriter(Span<byte> buffer)
        {
            _buffer = buffer;
            _position = 0;
        }

        /// <summary>
        /// Gets the remaining writable portion of the buffer.
        /// </summary>
        public readonly Span<byte> Remaining
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _buffer.Slice(_position);
        }

        /// <summary>
        /// Gets the number of bytes written so far.
        /// </summary>
        public readonly int BytesWritten
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _position;
        }

        /// <summary>
        /// Gets the number of bytes remaining available for writing.
        /// </summary>
        public readonly int RemainingBytes
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get => _buffer.Length - _position;
        }

        /// <summary>
        /// Checks if the specified number of bytes can be written to the buffer.
        /// </summary>
        /// <param name="count">Number of bytes to check.</param>
        /// <returns>True if count bytes are available; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool CanWrite(int count) => RemainingBytes >= count;

        /// <summary>
        /// Attempts to write a blittable structure to the buffer and advances the writer position.
        /// </summary>
        /// <typeparam name="T">The type of structure to write. Must be a blittable type.</typeparam>
        /// <param name="value">The value to write.</param>
        /// <returns>True if the structure was successfully written; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWrite<T>(T value) where T : struct
        {
            int size = Unsafe.SizeOf<T>();
            if (RemainingBytes < size)
                return false;

            MemoryMarshal.Write(_buffer.Slice(_position), in value);
            _position += size;
            return true;
        }

        /// <summary>
        /// Writes a blittable structure to the buffer and advances the writer position.
        /// Throws InvalidOperationException if insufficient space.
        /// </summary>
        /// <typeparam name="T">The type of structure to write. Must be a blittable type.</typeparam>
        /// <param name="value">The value to write.</param>
        /// <exception cref="InvalidOperationException">Thrown when buffer has insufficient space.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Write<T>(T value) where T : struct
        {
            if (!TryWrite(value))
                throw new InvalidOperationException($"Insufficient buffer space. Required: {Unsafe.SizeOf<T>()} bytes, Available: {RemainingBytes}");
        }

        /// <summary>
        /// Attempts to write the specified bytes to the buffer and advances the writer position.
        /// </summary>
        /// <param name="bytes">Bytes to write.</param>
        /// <returns>True if the bytes were successfully written; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWriteBytes(ReadOnlySpan<byte> bytes)
        {
            if (RemainingBytes < bytes.Length)
                return false;

            bytes.CopyTo(_buffer.Slice(_position));
            _position += bytes.Length;
            return true;
        }

        /// <summary>
        /// Writes the specified bytes to the buffer and advances the writer position.
        /// Throws InvalidOperationException if insufficient space.
        /// </summary>
        /// <param name="bytes">Bytes to write.</param>
        /// <exception cref="InvalidOperationException">Thrown when buffer has insufficient space.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteBytes(ReadOnlySpan<byte> bytes)
        {
            if (!TryWriteBytes(bytes))
                throw new InvalidOperationException($"Insufficient buffer space to write {bytes.Length} bytes. Available: {RemainingBytes}");
        }

        /// <summary>
        /// Attempts to skip the specified number of bytes in the buffer.
        /// Optionally clears the skipped bytes to zero for security.
        /// </summary>
        /// <param name="count">Number of bytes to skip.</param>
        /// <param name="clear">Whether to zero out the skipped bytes. Default is true for security.</param>
        /// <returns>True if the bytes were successfully skipped; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TrySkip(int count, bool clear = true)
        {
            if (RemainingBytes < count)
                return false;

            if (clear)
                _buffer.Slice(_position, count).Clear();
            
            _position += count;
            return true;
        }

        /// <summary>
        /// Skips the specified number of bytes in the buffer.
        /// Optionally clears the skipped bytes to zero for security.
        /// Throws InvalidOperationException if insufficient space.
        /// </summary>
        /// <param name="count">Number of bytes to skip.</param>
        /// <param name="clear">Whether to zero out the skipped bytes. Default is true for security.</param>
        /// <exception cref="InvalidOperationException">Thrown when buffer has insufficient space.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Skip(int count, bool clear = true)
        {
            if (!TrySkip(count, clear))
                throw new InvalidOperationException($"Insufficient buffer space to skip {count} bytes. Available: {RemainingBytes}");
        }

        /// <summary>
        /// Gets a writable slice at a specific offset from the current position without advancing.
        /// Useful for reserving space and writing later (e.g., group headers).
        /// </summary>
        /// <param name="offset">Offset from current position.</param>
        /// <param name="length">Length of the slice.</param>
        /// <param name="slice">When this method returns, contains the slice if successful; otherwise, an empty span.</param>
        /// <returns>True if the slice was successfully obtained; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public readonly bool TryGetSlice(int offset, int length, out Span<byte> slice)
        {
            if (offset < 0 || length < 0 || RemainingBytes < offset + length)
            {
                slice = default;
                return false;
            }

            slice = _buffer.Slice(_position + offset, length);
            return true;
        }

        /// <summary>
        /// Resets the writer to the specified position.
        /// Useful for overwriting previously written data.
        /// </summary>
        /// <param name="position">The new position. Must be between 0 and current position.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when position is invalid.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void Reset(int position = 0)
        {
            if (position < 0 || position > _buffer.Length)
                throw new ArgumentOutOfRangeException(nameof(position), position, $"Position must be between 0 and {_buffer.Length}");
            
            _position = position;
        }

        /// <summary>
        /// Attempts to encode a value using a custom encoder delegate and advances the writer position.
        /// Useful for schema evolution where encoding logic may vary by version.
        /// </summary>
        /// <typeparam name="T">The type to encode.</typeparam>
        /// <param name="encoder">The custom encoder delegate.</param>
        /// <param name="value">The value to encode.</param>
        /// <returns>True if encoding succeeded; otherwise, false.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool TryWriteWith<T>(SpanEncoder<T> encoder, T value)
        {
            if (encoder(Remaining, value, out int bytesWritten))
            {
                _position += bytesWritten;
                return true;
            }
            
            return false;
        }

        /// <summary>
        /// Encodes a value using a custom encoder delegate and advances the writer position.
        /// Throws InvalidOperationException if encoding fails.
        /// </summary>
        /// <typeparam name="T">The type to encode.</typeparam>
        /// <param name="encoder">The custom encoder delegate.</param>
        /// <param name="value">The value to encode.</param>
        /// <exception cref="InvalidOperationException">Thrown when encoding fails.</exception>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void WriteWith<T>(SpanEncoder<T> encoder, T value)
        {
            if (!TryWriteWith(encoder, value))
                throw new InvalidOperationException($"Failed to encode value using custom encoder. Available: {RemainingBytes} bytes");
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Composites\MessageHeader.cs" label="MessageHeader.cs" >
```csharp showLineNumbers 
using System.Runtime.InteropServices;
namespace SbeDemo.V0;
/// <summary>
/// 
/// </summary>
[StructLayout(LayoutKind.Sequential, Pack = 1)]
public partial struct MessageHeader
{
	public const int MESSAGE_SIZE = 8;
	public static bool TryParse(ReadOnlySpan<byte> buffer, out MessageHeader value, out ReadOnlySpan<byte> remaining)
	{
		if (buffer.Length < MESSAGE_SIZE)
		{
			value = default;
			remaining = default;
			return false;
		}
		value = MemoryMarshal.AsRef<MessageHeader>(buffer);
		remaining = buffer.Slice(MESSAGE_SIZE);
		return true;
	}
	/// <summary>
	/// 
	/// </summary>
	private ushort blockLength;
	public ushort BlockLength \{ readonly get => blockLength; set => blockLength = value; }
	/// <summary>
	/// 
	/// </summary>
	private ushort templateId;
	public ushort TemplateId \{ readonly get => templateId; set => templateId = value; }
	/// <summary>
	/// 
	/// </summary>
	private ushort schemaId;
	public ushort SchemaId \{ readonly get => schemaId; set => schemaId = value; }
	/// <summary>
	/// 
	/// </summary>
	private ushort version;
	public ushort Version \{ readonly get => version; set => version = value; }
	/// <summary>Returns a string representation of this struct for debugging.</summary>
	public readonly override string ToString() => $"MessageHeader {{ BlockLength={BlockLength}, TemplateId={TemplateId}, SchemaId={SchemaId}, Version={Version} }}";
	
	/// <summary>
	/// Reads the templateId from a buffer that starts with this header. Returns false if the buffer is too small.
	/// </summary>
	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
	public static bool TryReadTemplateId(ReadOnlySpan<byte> buffer, out ushort templateId)
	{
		if (buffer.Length < MESSAGE_SIZE) \{ templateId = 0; return false; }
		templateId = MemoryMarshal.AsRef<MessageHeader>(buffer).TemplateId;
		return true;
	}
	
	/// <summary>
	/// Reads the four standard header fields (blockLength, templateId, schemaId, version)
	/// in a single call. Returns false if the buffer is smaller than the header.
	/// </summary>
	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
	public static bool TryReadHeader(ReadOnlySpan<byte> buffer, out ushort blockLength, out ushort templateId, out ushort schemaId, out ushort version)
	{
		if (buffer.Length < MESSAGE_SIZE)
		{
			blockLength = 0; templateId = 0; schemaId = 0; version = 0;
			return false;
		}
		ref readonly var h = ref MemoryMarshal.AsRef<MessageHeader>(buffer);
		blockLength = h.BlockLength;
		templateId = h.TemplateId;
		schemaId = h.SchemaId;
		version = h.Version;
		return true;
	}
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Dispatcher\ISbeMessageHandler.cs" label="ISbeMessageHandler.cs" >
```csharp showLineNumbers 
// <auto-generated />
namespace SbeDemo.V0;

/// <summary>Handler interface dispatched to by <see cref="SbeDispatcher"/>. Implement as a <c>struct</c> for zero-cost devirtualized dispatch.</summary>
public partial interface ISbeMessageHandler
{
	/// <summary>Invoked when a <c>Trade</c> message is dispatched.</summary>
	void OnTrade(in TradeDataReader reader, int blockLength, int version);
	/// <summary>Invoked when an unknown templateId is encountered.</summary>
	void OnUnknownMessage(int templateId, int blockLength, int version, System.ReadOnlySpan<byte> payload);
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Dispatcher\SbeDispatcher.cs" label="SbeDispatcher.cs" >
```csharp showLineNumbers 
// <auto-generated />
namespace SbeDemo.V0;

/// <summary>
/// Issue #147: zero-cost message dispatcher. Reads the SBE message header from the buffer,
/// then routes to the appropriate <c>On{Msg}</c> method on <typeparamref name="T"/> based on <c>TemplateId</c>.
/// Because <typeparamref name="T"/> is constrained to <c>struct, ISbeMessageHandler</c>, the JIT
/// generates a specialized version per handler type and devirtualizes every dispatch call.
/// </summary>
public static partial class SbeDispatcher
{
	/// <summary>Decodes the header at the start of <paramref name="buffer"/> and dispatches to the matching handler method.</summary>
	/// <returns><c>true</c> if a known message was dispatched; <c>false</c> if the header could not be read or the templateId is unknown (in which case <c>OnUnknownMessage</c> is called).</returns>
	[System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
	public static bool Dispatch<T>(System.ReadOnlySpan<byte> buffer, ref T handler) where T : struct, ISbeMessageHandler
	{
		if (!MessageHeader.TryParse(buffer, out var header, out var payload))
			return false;

		int templateId = header.TemplateId;
		int blockLength = header.BlockLength;
		int version = header.Version;

		switch (templateId)
		{
			case 1:
			{
				if (!TradeData.TryParse(payload, blockLength, out var reader))
					return false;
				handler.OnTrade(in reader, blockLength, version);
				return true;
			}
			default:
				handler.OnUnknownMessage(templateId, blockLength, version, payload);
				return false;
		}
	}
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Messages\Trade.cs" label="Trade.cs" >
```csharp showLineNumbers 
using SbeDemo.V0;
using SbeDemo.V0.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
namespace SbeDemo.V0;
/// <summary>
/// Trade execution (Version 0)
/// </summary>
[StructLayout(LayoutKind.Explicit, Pack = 1)]
public partial struct TradeData
{
	/// <summary>
	/// Message Id
	/// </summary>
	public const int MESSAGE_ID = 1;
	/// <summary>
	/// Message Size
	/// </summary>
	public const int MESSAGE_SIZE = 24;
	/// <summary>
	/// Block length for wire protocol
	/// </summary>
	public const int BLOCK_LENGTH = MESSAGE_SIZE;
	/// <summary>
	/// 
	/// (MessageFieldDefinition)
	/// </summary>
	[FieldOffset(0)]
	private TradeId tradeId;
	public TradeId TradeId \{ readonly get => tradeId; set => tradeId = value; }
	/// <summary>
	/// 
	/// (MessageFieldDefinition)
	/// </summary>
	[FieldOffset(8)]
	private Price price;
	public Price Price \{ readonly get => price; set => price = value; }
	/// <summary>
	/// 
	/// (MessageFieldDefinition)
	/// </summary>
	[FieldOffset(16)]
	private Quantity quantity;
	public Quantity Quantity \{ readonly get => quantity; set => quantity = value; }
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryParse(ReadOnlySpan<byte> buffer, out TradeDataReader reader)
	{
		return TryParse(buffer, BLOCK_LENGTH, out reader);
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryParse(ReadOnlySpan<byte> buffer, int blockLength, out TradeDataReader reader)
	{
		if (buffer.Length < blockLength)
		{
			reader = default;
			return false;
		}
		reader = new TradeDataReader(buffer, blockLength);
		return true;
	}
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static bool TryParseWithReader(ref SpanReader reader, int blockLength, out TradeDataReader messageReader)
	{
		var remaining = reader.Remaining;
		if (remaining.Length < blockLength)
		{
			messageReader = default;
			return false;
		}
		messageReader = new TradeDataReader(remaining, blockLength);
		return true;
	}
	/// <summary>
	/// Encodes this Trade message to the provided buffer.
	/// </summary>
	/// <param name="buffer">The destination buffer.</param>
	/// <param name="bytesWritten">Number of bytes written on success.</param>
	/// <returns>True if encoding succeeded; otherwise, false.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool TryEncode(Span<byte> buffer, out int bytesWritten)
	{
		if (buffer.Length < MESSAGE_SIZE)
		{
			bytesWritten = 0;
			return false;
		}
		
		var writer = new SpanWriter(buffer);
		writer.Write(this);
		bytesWritten = MESSAGE_SIZE;
		return true;
	}
	/// <summary>
	/// Encodes this Trade message using an existing SpanWriter.
	/// Useful for composing multiple messages or adding headers.
	/// </summary>
	/// <param name="writer">The writer to use.</param>
	/// <returns>True if encoding succeeded; otherwise, false.</returns>
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public readonly bool TryEncodeWithWriter(ref SpanWriter writer)
	{
		return writer.TryWrite(this);
	}
	/// <summary>
	/// Encodes this Trade message to the provided buffer.
	/// Throws InvalidOperationException if encoding fails.
	/// </summary>
	/// <param name="buffer">The destination buffer.</param>
	/// <returns>Number of bytes written.</returns>
	/// <exception cref="InvalidOperationException">Thrown when buffer is too small.</exception>
	public readonly int Encode(Span<byte> buffer)
	{
		if (!TryEncode(buffer, out int bytesWritten))
		    throw new InvalidOperationException($"Failed to encode TradeData. Buffer size: {buffer.Length}, Required: {MESSAGE_SIZE}");
		
		return bytesWritten;
	}
	/// <summary>Returns a string representation of this struct for debugging.</summary>
	public readonly override string ToString() => $"TradeData {{ TradeId={TradeId}, Price={Price}, Quantity={Quantity} }}";
	/// <summary>
	/// Writes a pre-populated MessageHeader for this message type to the destination buffer.
	/// Sets BlockLength=BLOCK_LENGTH, TemplateId=1, SchemaId=1, Version=0.
	/// </summary>
	/// <param name="buffer">The destination buffer (must be at least MessageHeader.MESSAGE_SIZE bytes).</param>
	/// <returns>The number of header bytes written (MessageHeader.MESSAGE_SIZE).</returns>
	public static int WriteHeader(Span<byte> buffer)
	{
		ref var header = ref MemoryMarshal.AsRef<MessageHeader>(buffer);
		header.BlockLength = (ushort)BLOCK_LENGTH;
		header.TemplateId = 1;
		header.SchemaId = 1;
		header.Version = 0;
		return MessageHeader.MESSAGE_SIZE;
	}
}

/// <summary>
/// Zero-copy reader for TradeData messages.
/// Provides direct access to the message data in the underlying buffer without copying.
/// </summary>
public ref partial struct TradeDataReader
{
	private readonly ReadOnlySpan<byte> _buffer;
	private readonly int _blockLength;
	
	/// <summary>
	/// Total bytes consumed from the buffer (block + variable-length data).
	/// Updated after ReadGroups is called for messages with groups or varData.
	/// </summary>
	public int BytesConsumed \{ get; private set; }
	
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	internal TradeDataReader(ReadOnlySpan<byte> buffer, int blockLength)
	{
		_buffer = buffer;
		_blockLength = blockLength;
		BytesConsumed = blockLength;
	}
	
	/// <summary>
	/// Gets a readonly reference to the TradeData directly in the buffer (zero-copy).
	/// </summary>
	public ref readonly TradeData Data => ref Unsafe.As<byte, TradeData>(ref MemoryMarshal.GetReference(_buffer));
	
	/// <summary>
	/// The full source buffer this reader was constructed from (block + groups + varData).
	/// Note: the span may extend past the message; use <see cref="BytesConsumed"/> after <c>ReadGroups</c> to slice exactly.
	/// </summary>
	public readonly ReadOnlySpan<byte> Buffer => _buffer;
	
	/// <summary>
	/// The fixed-size message block, sized to the wire's blockLength.
	/// </summary>
	public readonly ReadOnlySpan<byte> Block => _buffer.Slice(0, _blockLength);
	
	/// <summary>The wire blockLength this reader was constructed with.</summary>
	public readonly int BlockLength => _blockLength;
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Types\Price.cs" label="Price.cs" >
```csharp showLineNumbers 
namespace SbeDemo.V0;
/// <summary>
/// 
/// </summary>
public readonly partial struct Price
{
	public readonly long Value;
	
	/// <summary>
	/// Initializes a new instance of Price with the specified value.
	/// </summary>
	public Price(long value)
	{
		Value = value;
	}
	
	/// <summary>
	/// Implicitly converts a long to Price.
	/// </summary>
	public static implicit operator Price(long value) => new Price(value);
	
	/// <summary>
	/// Explicitly converts a Price to long.
	/// </summary>
	public static explicit operator long(Price value) => value.Value;
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Types\Quantity.cs" label="Quantity.cs" >
```csharp showLineNumbers 
namespace SbeDemo.V0;
/// <summary>
/// 
/// </summary>
public readonly partial struct Quantity
{
	public readonly long Value;
	
	/// <summary>
	/// Initializes a new instance of Quantity with the specified value.
	/// </summary>
	public Quantity(long value)
	{
		Value = value;
	}
	
	/// <summary>
	/// Implicitly converts a long to Quantity.
	/// </summary>
	public static implicit operator Quantity(long value) => new Quantity(value);
	
	/// <summary>
	/// Explicitly converts a Quantity to long.
	/// </summary>
	public static explicit operator long(Quantity value) => value.Value;
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\SbeSourceGenerator\src\SbeSourceGeneratorDemo\obj\GX\SbeSourceGenerator\SbeSourceGenerator.SBESourceGenerator\trade_1E11964E\SbeDemo.V0\Types\TradeId.cs" label="TradeId.cs" >
```csharp showLineNumbers 
namespace SbeDemo.V0;
/// <summary>
/// 
/// </summary>
public readonly partial struct TradeId
{
	public readonly long Value;
	
	/// <summary>
	/// Initializes a new instance of TradeId with the specified value.
	/// </summary>
	public TradeId(long value)
	{
		Value = value;
	}
	
	/// <summary>
	/// Implicitly converts a long to TradeId.
	/// </summary>
	public static implicit operator TradeId(long value) => new TradeId(value);
	
	/// <summary>
	/// Explicitly converts a TradeId to long.
	/// </summary>
	public static explicit operator long(TradeId value) => value.Value;
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project SbeSourceGenerator ](/sources/SbeSourceGenerator.zip)

:::


### Share SbeSourceGenerator 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator&quote=SbeSourceGenerator" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator&text=SbeSourceGenerator:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator&title=SbeSourceGenerator" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator&title=SbeSourceGenerator&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FSbeSourceGenerator" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/SbeSourceGenerator

<SameCategory />

