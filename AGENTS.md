# AGENTS.md

Guidance for AI coding agents working in the **Collares** repository.

## Overview

**Collares** (**Coll**ections **a**nd **res**ources) is a lightweight C# library for building HATEOAS-style REST API responses with a uniform envelope (`resource`, `collection`, `info`) and hypermedia links (`hrefs`).

- **License**: Libraries and test projects are licensed under **LGPL-2.1** (`LICENSE`). Example code in `Src/Collares.WebApiExample` is released to the public domain.
- **Solution file**: `Collares.slnx` (repository root).

## Projects

| Project | Path | Target Framework(s) | Purpose |
| --- | --- | --- | --- |
| `Collares` | `Src/Collares/Collares.csproj` | `netstandard2.0;net8.0;net10.0` | Core HATEOAS response types, link helpers, and `ObjectExt.CopyFrom`. Zero external dependencies. |
| `Collares.AspNetCore` | `Src/Collares.AspNetCore/Collares.AspNetCore.csproj` | `net8.0;net10.0` | ASP.NET Core `IUrlHelper` extension methods (`AddHref`) for generating action/controller links. |
| `Collares.WebApiExample` | `Src/Collares.WebApiExample/Collares.WebApiExample.csproj` | `net10.0` | Sample ASP.NET Core Web API (`ShoppinglistController`) with Swagger/OpenAPI and an in-memory store. |
| `Collares.UnitTests` | `Src/Collares.UnitTests/Collares.UnitTests.csproj` | `net10.0` | MSTest unit tests for `Collares` and `Collares.AspNetCore`. |
| `Collares.WebApiExampleTests` | `Src/Collares.WebApiExampleTests/Collares.WebApiExampleTests.csproj` | `net10.0` | xUnit integration tests using `WebApplicationFactory<Program>` and `BDD.md` Gherkin specs. |

## Architecture & Key Types

- **`Collares.Base`** (`Src/Collares/Base/`):
  - `IWebApiResponse`: Common contract (`string Type`, `IDictionary<string, string> Hrefs`).
  - `WebApiResponseBase<TDATA>` and `WebApiResourceResponseBase<TDATA, TID>`, `WebApiCollectionResponseBase<TRESPONSE>`, `WebApiCollectionResponseBase<TRESPONSE, TDATA>`, `WebApiInfoResponseBase<TDATA>`: Low-level base classes without `new()` constraints (`Data` defaults to `default!`).
- **`Collares`** (`Src/Collares/`):
  - `WebApiResourceResponse<TDATA, TID>`: Abstract resource envelope (`type: "resource"`, `id: TID`, `data: TDATA`, `hrefs`).
  - `WebApiCollectionResponse<TRESPONSE>` and `WebApiCollectionResponse<TRESPONSE, TDATA>`: Collection envelope (`type: "collection"`, `data: ICollection<TRESPONSE>`, `hrefs`).
  - `WebApiInfoResponse<TDATA>`: Info/metadata envelope (`type: "info"`, `data: TDATA`, `hrefs`).
  - `WebApiResponseType` & `HrefType` (`Val2Type<T>`): Strongly typed enum wrappers whose `ToString()` returns lowercase invariant names (e.g., `"resource"`, `"collection"`, `"info"`, `"self"`, `"get"`, `"post"`, `"put"`, `"patch"`, `"delete"`).
  - `WebApiUtil.AddHref`: Fluent extension on `IWebApiResponse`; normalizes the relation key via `Val2Type<T>.ToString()` and **preserves the URL `value` casing**.
  - `ObjectExt.CopyFrom`: Shallow-copies matching public readable/writable properties using a `ConcurrentDictionary`-cached property map (skips non-public setters).
- **`Collares.AspNetCore`** (`Src/Collares.AspNetCore/`):
  - `WebApiResponseUrlExtensions.AddHref`: Resolves URLs via `IUrlHelper.Action(...)` and throws `InvalidOperationException` if route resolution returns `null`.
- **`Collares.WebApiExample`** (`Src/Collares.WebApiExample/`):
  - Organized into `Domain/` (`ShoppingListItem`), `Persistance/` (`IShoppingListStore`, `InMemoryShoppingListStore`, `PersistentShoppingListItem`), and `Controllers/` (`ShoppinglistController`).
  - `Program.cs` configures lowercase URLs (`RouteOptions.LowercaseUrls = true`), registers `IShoppingListStore` as a singleton, and exposes `public partial class Program` for `WebApplicationFactory<Program>`.

## Build, Test & CI

```powershell
dotnet restore Collares.slnx
dotnet build Collares.slnx --no-restore --configuration Release
dotnet test Collares.slnx --no-build --configuration Release --verbosity normal
```

- **CI/CD**: `.github/workflows/dotnet.yml` builds and tests `Collares.slnx` on .NET 8.0 and 10.0. Release workflows are in `release-create.yml` and `release-nuget.yml`.
- **SDK pinning**: See `global.json`.

## Coding Conventions

- **`Collares` compatibility**: Keep `Src/Collares` dependency-free (zero external NuGet packages) and compatible with `netstandard2.0` (avoid `net8.0+`-only APIs without `#if` guards).
- Follow `.editorconfig`:
  - **2-space indentation**, `utf-8`, trim trailing whitespace.
  - **K&R / same-line opening braces** (`csharp_new_line_before_open_brace = none`).
  - **Block-scoped namespaces** (`namespace Collares { ... }`).
  - **Private/internal fields**: `_camelCase`.
  - **Nullable & ImplicitUsings**: Enabled across all projects; keep `Collares`, `Collares.AspNetCore`, and `Collares.WebApiExample` warning-free.
- **Spelling**: `Collares` is whitelisted in `exclusion.dic` (referenced by `.editorconfig`).
- **Tests**:
  - `Collares.UnitTests` uses **MSTest**.
  - `Collares.WebApiExampleTests` uses **xUnit**; keep `Src/Collares.WebApiExampleTests/BDD.md` and the xUnit tests in sync bidirectionally—when updating `BDD.md`, update the tests in `Collares.WebApiExampleTests`, and vice versa.
