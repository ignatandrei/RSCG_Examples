# Repository guidance

## Repository layout

- `v2/` is the active source for the examples and documentation. Treat `v1/` as legacy material unless the task explicitly concerns v1.
- `v2/rscg_examples/<Generator>/` contains one independent source-generator demo.
- `v2/rscg_examples/<Generator>/description.json` is the metadata record for a demo: NuGet/source links, categories-facing data, demo project, source files, and links.
- `v2/rscg_examples/<Generator>/src/` contains the demo solution and projects.
- `v2/RSCGExamplesData/GeneratorDataRec.json` is the FileBaseContext/EF database input that controls generator visibility, start date, and category.
- `v2/RSCGExamplesData/NoExample.json` records generators that cannot currently be included with an explanatory reason.
- `v2/Generator/` contains the Windows console application that gathers examples and generates documentation and release artifacts.
- `v2/rscg_examples_site/` is the Docusaurus 3 website. Generated/example docs live under `docs/RSCG-Examples/`.
- `docs/v2/` is the published GitHub Pages output copied from the Docusaurus build.

## Build and validation

Run commands from the repository root unless a path is shown explicitly.

```powershell
# Restore and build the documentation generator solution
cd v2
dotnet restore Generator.sln
dotnet build Generator.sln

# Run the documentation generator (Windows; path probing is built into Program.cs)
dotnet run --project Generator/Generator.csproj

# Build one example solution
dotnet build v2/rscg_examples/<Generator>/src/<Solution>.slnx

# Build one example project
dotnet build v2/rscg_examples/<Generator>/src/<Project>/<Project>.csproj

# Run tests from a test project
dotnet test v2/rscg_examples/<Generator>/src/<TestProject>.csproj

# Run one test by exact or partial method name
dotnet test v2/rscg_examples/<Generator>/src/<TestProject>.csproj --filter "FullyQualifiedName~<TestName>"
```

For the website:

```powershell
cd v2/rscg_examples_site
npm ci
npm run start
npm run build
```

The local documentation URL is `http://localhost:3000/RSCG_Examples/v2/docs/List-of-RSCG`.

- The active documentation pipeline is also validated by `.github/workflows/compile.yml`; pull requests use `.github/workflows/pr.yml`.
- `.github/workflows/node.js.yml` builds the Docusaurus site and copies `v2/rscg_examples_site/build/*` into `docs/v2/` when a `v*` tag is pushed.
- There is no repository-wide test suite or centralized lint configuration. Validate only the affected generator/demo solution and run the Docusaurus build for documentation changes.
- Use a test project's native framework syntax with `dotnet test`; many examples are demos rather than test projects.

## Architecture and generated content

`v2/Generator/Program.cs` starts `MultiGeneratorV2`, loads the file-backed EF catalog through `v2/GeneratorData/DbPatternContext.cs`, enumerates examples, and reads each `description.json`.

The generator pipeline:

1. Loads visible entries from `GeneratorDataRec.json`.
2. Reads each matching directory under `v2/rscg_examples/`.
3. Downloads NuGet/package metadata and upstream README content when local cache files are absent.
4. Generates Docusaurus pages, category/author indexes, code tours, video scenarios, and downloadable source/image/PDF assets.
5. Writes generated documentation into `v2/rscg_examples_site/`; release workflows publish it to `docs/v2/`.

The generator project uses RazorBlade/Razor templates (`*.cshtml`) for most generated text and is Windows-targeted (`net8.0-windows`, WinForms, and x86). Keep hard-coded repository-path fallbacks and Windows-only behavior in mind when changing `Program.cs` or video generation.

## Key repository conventions

- One generator is one directory under `v2/rscg_examples/`; keep its demo solution under `src/` and metadata at the directory root.
- A demo's `description.json` shape is defined by `Generator`, `Data`, and `Links` classes in `v2/Generator/`. Set `csprojDemo`, `csFiles`, `excludeDirectoryGenerated`, and `includeAdditionalFiles` to describe how the generator should present source and generated code.
- Categories come from `v2/GeneratorData/Category.cs`. The JSON catalog stores category numeric values, not enum names. Every visible catalog entry must have `Category != None`.
- Available categories (numeric value → enum name): `1 EnhancementProject`, `2 Constructor`, `3 MVVM`, `4 Builder`, `5 EnhancementClass`, `6 Mapper`, `7 DependencyInjection`, `8 FilesToCode`, `9 CodeToString`, `10 FunctionalProgramming`, `11 PrimitiveObsession`, `12 Templating`, `13 Tests`, `14 Database`, `15 API`, `16 Serializer`, `17 Optimizer`, `18 Disposer`, `19 Enum`, `20 Interface`, `21 Blazor`, `22 Hangfire`, `23 AOP`, `24 Bitwise`, `25 Actor`, `26 Mediator`, `27 SignalR`, `28 WinAPI`, `29 Clone`, `30 Equals`, `31 Linq`, `32 CommandLine`, `33 StateMachine`, `34 Console`, `35 Async`, `36 MVC`, `37 AI`, `38 RX`, `39 Mixin`, `40 Validator`, `41 Decorator`, `42 MCP`, `43 Bool`, `44 Profiler`, `45 Idempotency`, `46 Documentation`, `47 Audit`, `48 EntityFramework`. `None` is `0` and is not a valid category for a visible example.
- Mapping examples use `Category.Mapper`, whose numeric value is `6` in both `Category.cs` and `GeneratorDataRec.json`.
- New entries should normally update `v2/RSCGExamplesData/GeneratorDataRec.json` and add `v2/rscg_examples/<Name>/description.json`, demo code, and local documentation assets.
- Do not manually replace `rscg_examples_site/docs/RSCG-Examples/` or `docs/v2/` as a substitute for generator changes; these are generated/published documentation outputs.
- `video.json` scripts are processed by the generator/video tooling and intentionally contain the template-emitted line `SpeakTest=" "},` after some browser steps. Preserve this syntax when editing or generating these files.
- The active Docusaurus config is `v2/rscg_examples_site/docusaurus.config.js`; the npm scripts and package lock are the source of truth for the website toolchain.

## Adding a new example

1. Use the issue or request to identify the upstream project and NuGet package. Confirm that it is a source generator relevant to this repository.
2. Search `v2/rscg_examples/` and `GeneratorDataRec.json` before creating files. If the package already has an example, improve that example instead of creating a duplicate.
3. Choose the closest category from `v2/GeneratorData/Category.cs`. New visible examples need a non-`None` category, recorded as its numeric value in `GeneratorDataRec.json`.
4. For a new example, create `v2/rscg_examples/<Name>/description.json` and a focused demo project under `src/`. Follow the existing `description.json` shape, including the package/source links, demo project path, and the source files the site should display.
5. Add or update the catalog entry in `v2/RSCGExamplesData/GeneratorDataRec.json`. If the example cannot currently be included, record the reason in `NoExample.json` instead.
6. Build the example solution. Run the demo with representative input when it is executable, and run its tests when it has a test project. Fix the sample so its documented/representative invocation succeeds.
7. Do not hand-edit generated pages under `rscg_examples_site/docs/RSCG-Examples/` or `docs/v2/`; update the inputs and let the documentation pipeline regenerate them.

## Upstream package verification

- Verify the package and its README from the NuGet package page and upstream repository before designing the demo.
- Prefer the latest stable package version. If a prerelease version is required, record the reason in the example.
- Use the package's documented API and terminology; do not infer attribute names or generated behavior.
- Categorize by behavior rather than library name. For example, method-cloning variants are `Templating`, while object-cloning generators are `Clone`.

## Generated source validation

- Set `EmitCompilerGeneratedFiles` and `CompilerGeneratedFilesOutputPath` when the demo package emits inspectable source files.
- Build the example solution and inspect files under `obj/GX/` to verify that the generator produces the expected members.
- Keep `obj/`, generated output, and IDE/build artifacts out of source changes; only source files and repository metadata belong in the example.
