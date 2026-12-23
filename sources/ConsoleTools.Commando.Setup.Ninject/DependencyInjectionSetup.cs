using System.Reflection;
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
	/// specified assemblies, using the default command line syntax, <see cref="PosixSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this IKernel kernel, params Assembly[] assemblies)
	{
		RegisterCommando(kernel, typeof(PosixSyntax), assemblies);
	}

	/// <summary>
	/// Registers the Commando services, the built-in commands and the commands and views found in the
	/// specified assemblies, using the specified command line syntax, which must implement
	/// <see cref="ICliSyntax"/>.
	/// </summary>
	public static void RegisterCommando(this IKernel kernel, Type commandParserType, params Assembly[] assemblies)
	{
		IReadOnlyList<ServiceRegistration> registrations = CommandoServices.CreateRegistrations(commandParserType, assemblies);
		kernel.BindServices(registrations);
	}
}