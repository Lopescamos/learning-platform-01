using Cortex.Mediator.Commands;

namespace eb12258u20241d958.API.Shared.Infrastructure.Mediator.Cortex.Configuration;

/// <summary>Command pipeline behavior placeholder used for logging around command handling.</summary>
/// <remarks>Kevin Lopez</remarks>
public class LoggingCommandBehavior<TCommand>
    : ICommandPipelineBehavior<TCommand> where TCommand : ICommand
{
    public async Task Handle(
        TCommand command,
        CommandHandlerDelegate next,
        CancellationToken ct)
    {
        await next();
    }
}
