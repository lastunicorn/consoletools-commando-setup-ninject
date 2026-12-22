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

## Documentation

- [doc/code-conventions.md](doc/code-conventions.md): the C# conventions, imported at the end of this file.

## Changelog

Every change gets an entry under `## Unreleased` at the top of `CHANGELOG.md`, in the same commit as the change. An entry is a list item that starts with its tag:

- `[new]`: a new feature
- `[change]`: changed behavior
- `[bugfix]`: a bug fix
- `[delete]`: a removed feature
- `[none]`: a change outside the code (build, CI, docs)

For example: `- [bugfix] Loading a missing file returns NotFound instead of throwing.` A long entry continues on the next lines, indented with 2 spaces.

Don't rename the `Unreleased` section or edit `releasenotes.txt`: the `dotnet-lib-release` skill does both at release time.

@doc/code-conventions.md
