using Ninject;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject;

/// <summary>
/// Builds a Commando <see cref="Application"/> whose commands, views and services are created by
/// the Ninject dependency injection container.
/// </summary>
public class ApplicationBuilder : ApplicationBuilderBase<ApplicationBuilder>
{
	private readonly List<Action<IKernel>> configureServicesActions = [];

	private ApplicationBuilder()
	{
	}

	/// <summary>
	/// Creates a new <see cref="ApplicationBuilder"/>, with the built-in commands, like help, already
	/// registered.
	/// </summary>
	public static ApplicationBuilder Create()
	{
		return new ApplicationBuilder();
	}

	/// <summary>
	/// Binds more services in the Ninject <see cref="IKernel"/>, like the ones the commands depend on.
	/// The action runs when the application is built, after the Commando services are bound. With
	/// Ninject, two bindings of the same service make resolving it fail, so replacing a Commando
	/// service needs <c>kernel.Rebind</c>.
	/// </summary>
	public ApplicationBuilder ConfigureServices(Action<IKernel> action)
	{
		if (action == null)
			throw new ArgumentNullException(nameof(action));

		configureServicesActions.Add(action);

		return this;
	}

	/// <summary>
	/// Binds the services in a new Ninject kernel, then runs the actions given to
	/// <see cref="ConfigureServices"/>. Disposing it disposes the singletons that it created.
	/// </summary>
	protected override BuiltContainer BuildContainer(IReadOnlyList<ServiceRegistration> registrations)
	{
		IKernel kernel = new StandardKernel();
		kernel.BindServices(registrations);

		foreach (Action<IKernel> action in configureServicesActions)
			action(kernel);

		return new BuiltContainer(x => kernel.Get(x), kernel.Dispose);
	}
}