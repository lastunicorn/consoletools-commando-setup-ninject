# ConsoleTools.Commando.Setup.Ninject

[![GitHub Repo](https://img.shields.io/badge/github-repo-blue?logo=github)](https://github.com/lastunicorn/consoletools-commando-setup-ninject) [![GitHub Build](https://img.shields.io/github/actions/workflow/status/lastunicorn/consoletools-commando-setup-ninject/build-master.yml?logo=github)](https://github.com/lastunicorn/consoletools-commando-setup-ninject/actions/workflows/build-master.yml) [![NuGet Version](https://img.shields.io/nuget/v/ConsoleTools.Commando.Setup.Ninject?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando.Setup.Ninject) [![NuGet Downloads](https://img.shields.io/nuget/dt/ConsoleTools.Commando.Setup.Ninject?logo=nuget)](https://www.nuget.org/packages/ConsoleTools.Commando.Setup.Ninject)

`ConsoleTools.Commando.Setup.Ninject` is a .NET library that configures ConsoleTools.Commando to use Ninject as its dependency injection container.

## Installation

Package Manager:

```powershell
Install-Package ConsoleTools.Commando.Setup.Ninject
```

.NET CLI:

```bash
dotnet add package ConsoleTools.Commando.Setup.Ninject
```

> **Note**
>
> - The `ConsoleTools.Commando` package will be automatically included.

## Runtime Requirements

- Library target framework: `.NET 8.0` (`net8.0`)

## Quick Start

### 1) Build and run the `Application`

```c#
internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        return await ApplicationBuilder.Create()
            .RegisterCommandsFrom(typeof(ReadCommand).Assembly) // Provide here the assembly containing your commands.
            .RunAsync(args);
    }
}
```

`RunAsync` builds the application, runs it, disposes the kernel, and returns the exit code. Disposing it disposes the services that it created, like files or connections, but not the instances given to `UseSyntax` or `UseConsoleOutput`. Ninject disposes only the singletons: it does not keep the transient services, the commands and the views included, and it does not dispose a service that implements only `IAsyncDisposable`. A failure while building the application, like a service registered in `ConfigureServices` that throws, is reported like a failure of a command: through the `HandleExceptions` handler, with exit code 1. So is a failure while disposing the kernel, once the run is over, which keeps the exit code of the run when it is not 0.

`Build()` returns the `Application` instead, for an application that runs it itself. The builder then keeps the kernel: dispose the builder once the application has run.

```c#
await using ApplicationBuilder applicationBuilder = ApplicationBuilder.Create()
    .RegisterCommandsFrom(typeof(ReadCommand).Assembly);

Application application = applicationBuilder.Build();
return await application.RunAsync(args);
```

### 2) Create your commands

```c#
[NamedCommand("read", Description = "Display the content of a text file.")]
internal class ReadCommand : IConsoleCommand
{
    [NamedParameter("file", ShortName = 'f', Description = "The full path of the file.")]
    public string FilePath { get; set; }

    public Task Execute()
    {
        ...
    }
}
```

## Demo Projects

The repository includes two sample CLI projects:

- `sources/ConsoleTools.Commando.Setup.Ninject.Demo.Builder`: sets up the application with the `ApplicationBuilder`, the recommended approach.
- `sources/ConsoleTools.Commando.Setup.Ninject.Demo.DependencyInjection`: sets up the application by registering Commando into a Ninject `StandardKernel` with `RegisterCommando`.

You can use these projects as reference implementations.

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE) file for details.
