using Ninject;
using Ninject.Syntax;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject;

internal static class KernelExtensions
{
	/// <summary>
	/// Binds the Commando services in the Ninject kernel.
	/// </summary>
	public static void BindServices(this IKernel kernel, IEnumerable<ServiceRegistration> registrations)
	{
		foreach (ServiceRegistration registration in registrations)
			BindService(kernel, registration);
	}

	private static void BindService(IKernel kernel, ServiceRegistration registration)
	{
		IBindingToSyntax<object> bindingToSyntax = kernel.Bind(registration.ServiceType);

		if (registration.Instance != null)
		{
			bindingToSyntax.ToConstant(registration.Instance);
			return;
		}

		IBindingWhenInNamedWithOrOnSyntax<object> binding = registration.Factory != null
			? bindingToSyntax.ToMethod(x => registration.Factory(type => x.Kernel.Get(type)))
			: bindingToSyntax.To(registration.ImplementationType);

		if (registration.Lifetime == RegistrationLifetime.Singleton)
			binding.InSingletonScope();
		else
			binding.InTransientScope();
	}
}