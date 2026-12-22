using DustInTheWind.ConsoleTools.Commando.Metadata;
using DustInTheWind.ConsoleTools.Commando.Routing;
using Ninject;

namespace DustInTheWind.ConsoleTools.Commando.Setup.Ninject;

internal class CommandFactory : ICommandFactory
{
	private readonly IKernel context;

	public CommandFactory(IKernel context)
	{
		this.context = context ?? throw new ArgumentNullException(nameof(context));
	}

	public object Create(CommandMetadata commandMetadata)
	{
		switch (commandMetadata.CommandKind)
		{
			case CommandKind.None:
				throw new TypeIsNotCommandException(commandMetadata.Type);

			case CommandKind.WithoutResult:
			case CommandKind.WithResult:
				return context.Get(commandMetadata.Type);

			default:
				throw new ArgumentOutOfRangeException();
		}
	}

	public object CreateView(Type viewType)
	{
		return context.Get(viewType);
	}
}