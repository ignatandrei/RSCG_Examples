# DotNetBrightener.Mapper

DotNetBrightener.Mapper is a source generator for compile-time DTO and projection mapping in .NET.

The `MappingTarget<TSource>` attribute defines the target DTO from a source model. The generator creates mapped properties, a constructor that accepts the source type, and a `Projection` expression for LINQ and EF Core queries. Properties can be excluded from the generated target.

Package: https://www.nuget.org/packages/DotNetBrightener.Mapper/
Source: https://github.com/dotnetbrightener/dotnet-brightener-framework
