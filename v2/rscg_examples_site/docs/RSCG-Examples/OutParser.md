---
sidebar_position: 3020
title: 302 - OutParser
description: Parsing typed values and collections from strings using templates
slug: /OutParser
---
import Tabs from '@theme/Tabs';
import TabItem from '@theme/TabItem';
import TOCInline from '@theme/TOCInline';
import SameCategory from '../Categories/_PrimitiveSerializer.mdx';

# OutParser  by Anton Bergaker


<TOCInline toc={toc}  minHeadingLevel={2}  maxHeadingLevel={2} />

## NuGet / site data
[![Nuget](https://img.shields.io/nuget/dt/OutParser?label=OutParser)](https://www.nuget.org/packages/OutParser/)
[![GitHub last commit](https://img.shields.io/github/last-commit/AntonBergaker/OutParser?label=updated)](https://github.com/AntonBergaker/OutParser)
![GitHub Repo stars](https://img.shields.io/github/stars/AntonBergaker/OutParser?style=social)

## Details

### Info
:::info

Name: **OutParser**

A C# string parser based on simple templates using source generators.

Author: Anton Bergaker

NuGet: 
*https://www.nuget.org/packages/OutParser/*   


You can find more details at https://github.com/AntonBergaker/OutParser

Source: https://github.com/AntonBergaker/OutParser

:::

### Author
:::note
Anton Bergaker 
![Alt text](https://github.com/AntonBergaker.png)
:::

## Original Readme
:::note

### OutParser
OutParser is a [nuget](https://www.nuget.org/packages/OutParser) library enabling simple string parsing following a simple template pattern.

Example usage:
```csharp
using OutParsing;

string input = "I selected 69";
OutParser.Parse(input, "I selected {value}", out int value);

Console.WriteLine(value); // Prints 69
```

###### Usage
######### Installing
OutParser requires .NET 9.0 as it makes use of [Interceptors](https://github.com/dotnet/roslyn/blob/main/docs/features/interceptors.md). The recommended way to add OutParser to your project is to install it from [nuget](https://www.nuget.org/packages/OutParser).

######### Supported types
OutParser supports anything that implements IParseable\<T\> and ISpanParseable\<T\>, which includes many common types in .NET. This also means you can use your own types by having them implement either of the two interfaces.

######### Collections
The parser supports Lists and Arrays. A separator is provided after the colon in the template string, like this: `OutParser.Parse("1,2,3", "{numbers:,}", out List<int> values);`.


:::

### About
:::note

Parsing typed values and collections from strings using templates


OutParser generates interceptors for literal templates. It requires .NET 9 or later and the OutParsing interceptor namespace.


:::

## How to use

### Example (source csproj, source files)

<Tabs>

<TabItem value="csproj" label="CSharp Project">

This is the CSharp Project that references **OutParser**
```xml showLineNumbers {12}
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <InterceptorsNamespaces>$(InterceptorsNamespaces);OutParsing</InterceptorsNamespaces>
    <EmitCompilerGeneratedFiles>true</EmitCompilerGeneratedFiles>
    <CompilerGeneratedFilesOutputPath>$(BaseIntermediateOutputPath)GX</CompilerGeneratedFilesOutputPath>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="OutParser" Version="1.1.1" />
  </ItemGroup>
</Project>

```

</TabItem>

  <TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\OutParser\src\OutParserDemo\Program.cs" label="Program.cs" >

  This is the use of **OutParser** in *Program.cs*

```csharp showLineNumbers 
using OutParsing;

OutParser.Parse("I selected 69", "I selected {value}", out int value);
Console.WriteLine($"Selected: {value}");

OutParser.Parse("1,2,3", "{numbers:,}", out List<int> numbers);
Console.WriteLine($"Numbers: {string.Join(", ", numbers)}");

foreach (string input in new[] \{ "x = 5", "x = invalid" })
{
    if (OutParser.TryParse(input, "x = {x}", out int x))
        Console.WriteLine($"Parsed: {x}");
    else
        Console.WriteLine($"Could not parse: {input}");
}

```
  </TabItem>

</Tabs>

### Generated Files

Those are taken from $(BaseIntermediateOutputPath)\GX
<Tabs>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\OutParser\src\OutParserDemo\obj\GX\OutParser.Generator\OutParser.Generator.OutParserGenerator\OutParser.Core.g.cs" label="OutParser.Core.g.cs" >
```csharp showLineNumbers 
#nullable enable
namespace OutParsing {
	internal static partial class OutParser {
        private struct OutParserInstance {
            private readonly string _inputString;
            private readonly string[] _templateComponents;
            private int _currentIndex;
            private int _currentStringPosition;

            public OutParserInstance(string input, string[] templateComponents) {
                _inputString = input;
                _currentIndex = 1;
                _currentStringPosition = templateComponents[0].Length;
                _templateComponents = templateComponents;
            }

            private delegate T ParsableConvertMethod<T>(global::System.ReadOnlySpan<char> span);

            private static ParsableConvertMethod<T> GetParsableConvertMethod<T>()
                where T : global::System.IParsable<T> => 
                static x => T.Parse(new string(x), System.Globalization.CultureInfo.InvariantCulture);

            private static ParsableConvertMethod<T> GetSpanParsableConvertMethod<T>()
                where T : global::System.ISpanParsable<T> =>
                static x => T.Parse(x, System.Globalization.CultureInfo.InvariantCulture);


            #region Single Parsable
            public T GetParsable<T>() where T : global::System.IParsable<T> {
                return GetSpanParsableFunction(GetParsableConvertMethod<T>());
            }

            public T GetSpanParsable<T>() where T : global::System.ISpanParsable<T> {
                return GetSpanParsableFunction(GetSpanParsableConvertMethod<T>());
            }

            private T GetSpanParsableFunction<T>(ParsableConvertMethod<T> parseFunction) {
                var nextString = GetNextPart();
                return parseFunction(nextString);
            }
            #endregion

            #region List Parsable
            public global::System.Collections.Generic.List<T> GetParsableList<T>(string separator) where T : global::System.IParsable<T> {
                return GetSpanParsableListFunction(GetParsableConvertMethod<T>(), separator);
            }

            public global::System.Collections.Generic.List<T> GetSpanParsableList<T>(string separator) where T : global::System.ISpanParsable<T> {
                return GetSpanParsableListFunction(GetSpanParsableConvertMethod<T>(), separator);
            }

            private global::System.Collections.Generic.List<T> GetSpanParsableListFunction<T>(ParsableConvertMethod<T> parseFunction, string separator) {
                var chars = GetNextPart();
                var list = new global::System.Collections.Generic.List<T>();

                while (true) {
                    int index = System.MemoryExtensions.IndexOf(chars, separator);
                    if (index == -1) {
                        list.Add(parseFunction(chars));
                        break;
                    }

                    list.Add(parseFunction(chars[..index]));
                    chars = chars[(index + separator.Length)..];

                }

                return list;
            }
            #endregion

            private delegate (bool Success, T Result) TryParsableConvertMethod<T>(global::System.ReadOnlySpan<char> span);
            private static TryParsableConvertMethod<T> TryGetParsableConvertMethod<T>()
                where T : global::System.IParsable<T> => 
                static x => {
                    var result = T.TryParse(new string(x), System.Globalization.CultureInfo.InvariantCulture, out var list);
                    return (result, list!);
                };
            private static TryParsableConvertMethod<T> TryGetSpanParsableConvertMethod<T>()
                where T : global::System.ISpanParsable<T> => 
                static x => {
                    var result = T.TryParse(x, System.Globalization.CultureInfo.InvariantCulture, out var list);
                    return (result, list!);
                };

            #region Single TryParsable
            public bool TryGetParsable<T>([System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T result) where T : global::System.IParsable<T> {
                return TryGetSpanParsableFunction(TryGetParsableConvertMethod<T>(), out result);
            }

            public bool TryGetSpanParsable<T>([System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T result) where T : global::System.ISpanParsable<T> {
                return TryGetSpanParsableFunction(TryGetSpanParsableConvertMethod<T>(), out result);
            }

            private bool TryGetSpanParsableFunction<T>(TryParsableConvertMethod<T> parseFunction, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out T result) {
                if (TryGetNextPart(out var nextString) == false) {
                    result = default;
                    return false;
                }
                var (success, parseResult) = parseFunction(nextString);
                result = parseResult;
                return success;
            }
            #endregion

            #region List TryParsable
            public bool TryGetParsableList<T>(string separator, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out global::System.Collections.Generic.List<T> list) where T : global::System.IParsable<T> {
                return TryGetSpanParsableListFunction(TryGetParsableConvertMethod<T>(), separator, out list);
            }
            public bool TryGetSpanParsableList<T>(string separator, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out global::System.Collections.Generic.List<T> list) where T : global::System.ISpanParsable<T> {
                return TryGetSpanParsableListFunction(TryGetSpanParsableConvertMethod<T>(), separator, out list);
            }

            private bool TryGetSpanParsableListFunction<T>(TryParsableConvertMethod<T> parseFunction, string separator, [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out global::System.Collections.Generic.List<T> list) {
                list = default;
                if (TryGetNextPart(out var chars) == false) {
                    return false;
                }
                var workingList = new global::System.Collections.Generic.List<T>();

                while (true) {
                    int index = System.MemoryExtensions.IndexOf(chars, separator);
                    if (index == -1) {
                        var (innerSuccess, innerResult) = parseFunction(chars);
                        if (innerSuccess == false) {
                            return false;
                        }
                        workingList.Add(innerResult);
                        break;
                    }

                    var (success, result) = parseFunction(chars[..index]);
                    if (success == false) {
                        return false;
                    }
                    workingList.Add(result);
                    chars = chars[(index + separator.Length)..];
                }

                list = workingList;
                return true;
            }

            #endregion

            private bool TryGetNextPart(out global::System.ReadOnlySpan<char> chars) {
                chars = default;

                if (_currentStringPosition > _inputString.Length) {
                    return false;
                }

                // Final bit
                if (_currentIndex >= _templateComponents.Length) {
                    chars = global::System.MemoryExtensions.AsSpan(_inputString, _currentStringPosition, _inputString.Length - _currentStringPosition);
                    return true;
                }

                string nextPart = _templateComponents[_currentIndex++];
                int index = _inputString.IndexOf(nextPart, _currentStringPosition);

                if (index <= -1) {
                    return false;
                }

                var startPos = _currentStringPosition;
                _currentStringPosition = index + nextPart.Length;
                chars = global::System.MemoryExtensions.AsSpan(_inputString, startPos, index - startPos);
                return true;
            }

            private global::System.ReadOnlySpan<char> GetNextPart() {
                if (_currentStringPosition > _inputString.Length) {
                    throw new global::System.Exception("Tried to read beyond the size of the input string. This usually means the provided string is missing parts of the template.");
                }

                // Final bit
                if (_currentIndex >= _templateComponents.Length) {
                    return global::System.MemoryExtensions.AsSpan(_inputString, _currentStringPosition, _inputString.Length - _currentStringPosition);
                }

                string nextPart = _templateComponents[_currentIndex++];
                int index = _inputString.IndexOf(nextPart, _currentStringPosition);

                if (index <= -1) {
                    throw new global::System.Exception(
                        $"Failed to find the next part of the template: \"{nextPart}\" in the remainder of the input string. " +
                        $"Make sure the template matches the input string, and that any previous parsed part does not contain the substring: \"{nextPart}\""
                    );
                }

                var startPos = _currentStringPosition;
                _currentStringPosition = index + nextPart.Length;
                return global::System.MemoryExtensions.AsSpan(_inputString, startPos, index - startPos);
            }
        }
    }
}
```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\OutParser\src\OutParserDemo\obj\GX\OutParser.Generator\OutParser.Generator.OutParserGenerator\OutParser.Interceptors.g.cs" label="OutParser.Interceptors.g.cs" >
```csharp showLineNumbers 
namespace OutParsing {
	partial class OutParser {
		public class Interceptors {
			[System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "l0ROh/otEKgskXYRNxGRaR8AAABQcm9ncmFtLmNz")]
			public static void ParseIntercept0(string input, string template, out int value0) {
				var instance = new OutParserInstance(input, [
					"I selected "
				]);
				value0 = instance.GetSpanParsable<int>();
			}
			[System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "l0ROh/otEKgskXYRNxGRaZMAAABQcm9ncmFtLmNz")]
			public static void ParseIntercept1(string input, string template, out System.Collections.Generic.List<int> value0) {
				var instance = new OutParserInstance(input, [
					""
				]);
				value0 = instance.GetSpanParsableList<int>(",");
			}
			[System.Runtime.CompilerServices.InterceptsLocationAttribute(1, "l0ROh/otEKgskXYRNxGRaVsBAABQcm9ncmFtLmNz")]
			public static bool TryParseIntercept2(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out int value0) {
				value0 = default;
				var instance = new OutParserInstance(input, [
					"x = "
				]);
				if (instance.TryGetSpanParsable<int>(out value0) == false) return false;
				return true;
			}
		}
	}
}
namespace System.Runtime.CompilerServices {
#pragma warning disable CS9113
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
	file sealed class InterceptsLocationAttribute(int version, string data) : Attribute {
	}
#pragma warning restore CS9113
}

```
  </TabItem>


<TabItem value="D:\gth\RSCG_Examples\v2\rscg_examples\OutParser\src\OutParserDemo\obj\GX\OutParser.Generator\OutParser.Generator.OutParserGenerator\OutParser.Parse.g.cs" label="OutParser.Parse.g.cs" >
```csharp showLineNumbers 
#nullable enable
namespace OutParsing {
	partial class OutParser {
		public static void Parse(string input, string template) \{ }
		public static void Parse<T0>(string input, string template, out T0 value0) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1>(string input, string template, out T0 value0, out T1 value1) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2>(string input, string template, out T0 value0, out T1 value1, out T2 value2) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6, T7>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6, out T7 value7) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6, T7, T8>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6, out T7 value7, out T8 value8) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6, out T7 value7, out T8 value8, out T9 value9) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6, out T7 value7, out T8 value8, out T9 value9, out T10 value10) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static void Parse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(string input, string template, out T0 value0, out T1 value1, out T2 value2, out T3 value3, out T4 value4, out T5 value5, out T6 value6, out T7 value7, out T8 value8, out T9 value9, out T10 value10, out T11 value11) {
			throw new global::System.NotImplementedException("OutParser Parse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse(string input, string template) \{ return true; }
		public static bool TryParse<T0>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6, T7>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T7 value7) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6, T7, T8>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T7 value7, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T8 value8) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T7 value7, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T8 value8, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T9 value9) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T7 value7, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T8 value8, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T9 value9, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T10 value10) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
		public static bool TryParse<T0, T1, T2, T3, T4, T5, T6, T7, T8, T9, T10, T11>(string input, string template, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T0 value0, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T1 value1, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T2 value2, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T3 value3, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T4 value4, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T5 value5, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T6 value6, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T7 value7, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T8 value8, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T9 value9, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T10 value10, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out T11 value11) {
			throw new global::System.NotImplementedException("OutParser TryParse call is not implemented. This means the OutParser Generator was unable to emit any code. Please check your build output for errors.");
		}
	}
}

```
  </TabItem>


</Tabs>
## Useful

### Download Example (.NET  C#)

:::tip

[Download Example project OutParser ](/sources/OutParser.zip)

:::


### Share OutParser 

<ul>
  <li><a href="https://www.facebook.com/sharer/sharer.php?u=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser&quote=OutParser" title="Share on Facebook" target="_blank">Share on Facebook</a></li>
  <li><a href="https://twitter.com/intent/tweet?source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser&text=OutParser:%20https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser" target="_blank" title="Tweet">Share in Twitter</a></li>
  <li><a href="http://www.reddit.com/submit?url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser&title=OutParser" target="_blank" title="Submit to Reddit">Share on Reddit</a></li>
  <li><a href="http://www.linkedin.com/shareArticle?mini=true&url=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser&title=OutParser&summary=&source=https%3A%2F%2Fignatandrei.github.io%2FRSCG_Examples%2Fv2%2Fdocs%2FOutParser" target="_blank" title="Share on LinkedIn">Share on Linkedin</a></li>
</ul>

https://ignatandrei.github.io/RSCG_Examples/v2/docs/OutParser

<SameCategory />

