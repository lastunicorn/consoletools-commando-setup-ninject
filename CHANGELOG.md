# ConsoleTools.Commando.Setup.Ninject

## Unreleased

## v3.0.1

- [change] References ConsoleTools.Commando 3.0.1.
- [change] The package has a new icon, the one of ConsoleTools.Commando: a C around a gold prompt
  chevron, on olive.

## v3.0.0-beta

- [change] References ConsoleTools.Commando 3.0.0-alpha.5. Its changes apply to the applications
  built with this package, like the values of the command line read in the invariant culture, and
  the errors and warnings written to stderr: see its changelog.
- [change] ApplicationBuilder derives from ApplicationBuilderBase<ApplicationBuilder>, from the
  ConsoleTools.Commando package. The methods it had are the same, except UseCommandParser, which is
  removed, so the code that calls the others compiles unchanged, but it must be recompiled.
- [new] UseSyntax(ICliSyntax), UseSyntax<TSyntax>() and UseSyntax(Type) choose the syntax, as in
  `UseSyntax(new WindowsSyntax())`. UseSyntax(Type) takes a type known only at run time, like one
  read from the configuration.
- [delete] UseCommandParser(Type) is removed. UseSyntax(Type) replaces it, or
  `UseSyntax<TSyntax>()` and `UseSyntax(new WindowsSyntax())`.
- [change] The syntax is created once, with ApplicationBuilder and with RegisterCommando: the
  application and the help command share it. It was created for each service that needed it.
- [new] HandleUsageErrors sets the handler of the usage errors, like an unknown command or a
  missing parameter.
- [new] ApplicationBuilder gets the other methods of ApplicationBuilderBase: UseParsingCulture
  chooses the culture in which the values of the command line are read, AddValueConverter converts
  the values of a type, UseConsoleOutput chooses where the errors, the warnings, the help and the
  views are written, HandleUnknownArguments chooses what to do with the arguments that no parameter
  uses, and RegisterCommandsFromAssemblyContaining<T>() registers the commands of the assembly that
  contains T.
- [new] RunAsync builds the application, runs it, disposes the kernel and returns the exit code.
  Disposing the kernel disposes the singletons that it created, like files or connections, but not
  the instances given to UseSyntax or UseConsoleOutput. Ninject does not keep the transient
  services, so it does not dispose them. A failure while building the application, or while
  disposing the kernel, reaches the HandleExceptions handler and exits with code 1, or keeps the
  exit code of the run when it is not 0.
- [new] ApplicationBuilder is IAsyncDisposable. After Build(), dispose it once the application has
  run, to dispose the kernel: `await using ApplicationBuilder builder = ...`. Before, nothing
  disposed it.
- [change] ConfigureServices runs its action when the application is built, after the Commando
  services are bound, instead of at once. To replace a Commando service, the action binds it with
  kernel.Rebind: with Ninject, two bindings of the same service make resolving it fail.
- [change] A second Build throws InvalidOperationException.
- [change] RegisterCommando with a syntax type throws ArgumentException when the type is not a
  syntax, instead of failing when the application is resolved.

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
