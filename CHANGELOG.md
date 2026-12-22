# ConsoleTools.Commando.Setup.Ninject

## Unreleased

## v3.0.0-alpha.3

- [change] References ConsoleTools.Commando 3.0.0-alpha.3, and no longer ConsoleTools.Commando.Parsing.
  The default syntax is PosixSyntax, from the DustInTheWind.ConsoleTools.Commando.Syntax namespace,
  instead of the obsolete CliSyntax, which was the same syntax. An application that names CliSyntax
  itself uses PosixSyntax instead, or references ConsoleTools.Commando.Parsing.
- [change] An application that passes typeof(WindowsSyntax) to UseCommandParser or RegisterCommando
  imports DustInTheWind.ConsoleTools.Commando.Syntax instead of DustInTheWind.ConsoleTools.Commando.Parsing.

## v3.0.0-alpha.2

- [none] All text files use LF line endings on every OS, instead of CRLF for the C# files.
- [none] Moved from the ConsoleTools.Commando repository, with its two demos. It references
  ConsoleTools.Commando 3.0.0-alpha as NuGet packages and keeps the package ID
  ConsoleTools.Commando.Setup.Ninject.
- [change] Targets .NET 8.0 instead of .NET 6.0.
- [change] Licensed under MIT instead of GPL v3. The source files no longer carry the GPL header.
- [none] Reformatted the C# files with tabs.
- [none] Added the package icon.
- [none] Documented the public types, fixed the README sample to use IConsoleCommand, and renamed the
  Demo namespaces to match their folders.
