using System.Reflection;
using Ninject;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject.Demo.DependencyInjection;

internal class Setup
{
	public static IKernel ConfigureServices()
	{
		IKernel kernel = new StandardKernel();

		Assembly presentationAssembly = Assembly.GetExecutingAssembly();
		kernel.RegisterCommando(presentationAssembly);

		return kernel;
	}
}