# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

`ConsoleTools.Commando.Setup.Ninject` is a .NET library that configures ConsoleTools.Commando to use Ninject as its dependency injection container. It is published on nuget.org as `ConsoleTools.Commando.Setup.Ninject`, the package ID it had in the `ConsoleTools.Commando` repo. The assembly name and the root namespace keep the `DustInTheWind.` prefix.

The solution `ConsoleTools.Commando.Setup.Ninject.slnx` has four projects under `sources/`:

- `ConsoleTools.Commando.Setup.Ninject`: the library, the only project packed. Targets `net8.0`.
- `ConsoleTools.Commando.Setup.Ninject.Demo.Builder`: a console app that sets up the library with `ApplicationBuilder`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Ninject.Demo.DependencyInjection`: a console app that sets up the library with `RegisterCommando` on a `StandardKernel`. Targets `net10.0`.
- `ConsoleTools.Commando.Setup.Ninject.Tests`: the tests (xunit v3).

A second demo renames the first one: the demos are then named `ConsoleTools.Commando.Setup.Ninject.Demo.<Variant>`, the variant naming in PascalCase what each one shows (a setup approach, a scenario, a kind of host). Never mix `.Demo` with `.Demo.<Variant>`.

## Commands

```bash
dotnet build ConsoleTools.Commando.Setup.Ninject.slnx -c Release
dotnet test ConsoleTools.Commando.Setup.Ninject.slnx -c Release --no-build
dotnet run --project sources/ConsoleTools.Commando.Setup.Ninject.Demo.Builder
dotnet run --project sources/ConsoleTools.Commando.Setup.Ninject.Demo.DependencyInjection
```

## Architecture

The library holds only what is specific to Ninject. The setup itself is in the `ConsoleTools.Commando` package, in the `DustInTheWind.ConsoleTools.Commando.Setup` namespace, the parent of the library's namespace:

- `ApplicationBuilder` derives from `ApplicationBuilderBase<ApplicationBuilder>` of the core, which has the `RegisterCommandsFrom...` methods, `UseSyntax`, `UseParsingCulture`, `AddValueConverter`, `UseConsoleOutput`, `HandleExceptions`, `HandleUsageErrors`, `HandleUnknownArguments`, `Build`, `RunAsync` and `DisposeAsync`, and loads the built-in commands. A new builder setting goes in the core, not here. The builder adds:
  - `Create()`, over a private constructor;
  - `ConfigureServices(Action<IKernel>)`, which records the action;
  - `BuildContainer`, called by `Build`: it creates a `StandardKernel`, binds the Commando services, runs the recorded actions, and returns `new BuiltContainer(x => kernel.Get(x), kernel.Dispose)`, the synchronous form, since a kernel is not `IAsyncDisposable`. The core disposes the kernel when the run of `RunAsync` ends, or when the builder is disposed after `Build`. It disposes only the singletons: Ninject does not keep the transient services, the commands and views included, and does not know `IAsyncDisposable`. The actions come last, so the application can replace a Commando service, but only with `kernel.Rebind`: with Ninject, two bindings of the same service make resolving it fail.
- `KernelExtensions.BindServices` (internal) translates the `ServiceRegistration` list of the core into bindings: `ToConstant` for an `Instance`, in the transient scope, since Ninject disposes the constants of the singleton scope, its default for them, and an instance belongs to whoever gave it, `To(type)` for an `ImplementationType`, `ToMethod` for a `Factory`, with `InSingletonScope()` or `InTransientScope()` from the `Lifetime`.
- `DependencyInjectionSetup.RegisterCommando`, the legacy setup, binds `CommandoServices.CreateRegistrations(syntaxType, assemblies)` into the user's kernel. Without a syntax type, it uses `PosixSyntax`.

The list of services comes from the core, with its own `ICommandFactory`, which creates the commands and the views through the kernel. The adapter has no command factory.

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.

## Changelog

`CHANGELOG.md` and `releasenotes.txt` are written for the users of the package: the changelog is packed into it, and the release notes are shown on nuget.org. Record only what they need to know.

A change that affects the users gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change: a change to the public API or to its behavior, a fix of a bug in a released version, a change to the target frameworks, to the package dependencies or to the license. Any other change gets no entry: refactoring, non-public code, tests, the demos, build, CI, documentation, code style.

Describe what the users see, not how it was done: `- [bugfix] Loading a missing file returns NotFound instead of throwing.`, not `- [bugfix] Added a check in the file loader.`

The users see only the difference between two releases. A change to something already in the `Unreleased` section updates its entry instead of adding one: fixing a feature that was not released yet is not a `[bugfix]`, and removing it deletes its entry.

An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior, target frameworks, dependencies or license
- `[bugfix]`: a fix of a bug in a released version
- `[delete]`: a removed feature

A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
