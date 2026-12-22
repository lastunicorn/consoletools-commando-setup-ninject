using System.Reflection;
using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Parsing;
using DustInTheWind.ConsoleTools.Commando.Routing;
using DustInTheWind.ConsoleTools.Commando.Syntax;
using Ninject;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject;

/// <summary>
/// Registers Commando into an existing Ninject <see cref="IKernel"/>.
/// The recommended setup is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
public static class DependencyInjectionSetup
{
	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the default command line syntax, <see cref="CliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this IKernel kernel, params Assembly[] assemblies)
	{
		RegisterCommando(kernel, typeof(CliSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this IKernel kernel, Type commandParserType, params Assembly[] assemblies)
	{
		kernel.Bind<ICommandFactory>().To<CommandFactory>();
		kernel.Bind<ICliSyntax>().To(commandParserType);

		MetadataContext metadataContext = new();
		metadataContext.LoadFromAssemblyContaining<MetadataContext>();
		metadataContext.LoadFrom(assemblies);

		metadataContext.Freeze();

		kernel.Bind<MetadataContext>().ToConstant(metadataContext).InSingletonScope();

		foreach (Type type in metadataContext.Commands.GetCommandTypes())
			kernel.Bind(type).ToSelf();

		foreach (Type type in metadataContext.Views.GetViewTypes())
			kernel.Bind(type).ToSelf();

		kernel.Bind<Application>().ToSelf().InSingletonScope();
	}
}