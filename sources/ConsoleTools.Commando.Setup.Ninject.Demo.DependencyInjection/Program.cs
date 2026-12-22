using Ninject;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject.Demo.DependencyInjection;

/// <summary>
/// Note: The suggested setup approach is the one using <see cref="ApplicationBuilder"/>.
/// </summary>
internal static class Program
{
	private static async Task Main(string[] args)
	{
		IKernel container = Setup.ConfigureServices();

		Application application = container.Get<Application>();
		await application.RunAsync(args);
	}
}