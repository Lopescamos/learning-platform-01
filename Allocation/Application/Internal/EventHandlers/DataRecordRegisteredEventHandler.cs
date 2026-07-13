using LetPot.Platform.u20241d958.Allocation.Domain.Repositories;
using LetPot.Platform.u20241d958.Shared.Application.Internal.EventHandlers;
using LetPot.Platform.u20241d958.Shared.Domain.Model.Events;
using LetPot.Platform.u20241d958.Shared.Domain.Repositories;

namespace LetPot.Platform.u20241d958.Allocation.Application.Internal.EventHandlers;

/// <summary>
///     Reacts to <see cref="DataRecordRegisteredEvent" /> updating the referenced pot's preferred humidity level.
/// </summary>
/// <remarks>Kevin Lopez</remarks>
public class DataRecordRegisteredEventHandler(IPotRepository potRepository, IUnitOfWork unitOfWork)
    : IEventHandler<DataRecordRegisteredEvent>
{
    /// <inheritdoc />
    public Task Handle(DataRecordRegisteredEvent domainEvent, CancellationToken cancellationToken)
        => On(domainEvent, cancellationToken);

    private async Task On(DataRecordRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        var pot = await potRepository.FindByMacAddressAsync(domainEvent.PotMacAddress, cancellationToken);
        if (pot is null) return;

        if (pot.PreferredHumidityLevel != domainEvent.TargetHumidityLevel)
        {
            pot.UpdatePreferredHumidityLevel(domainEvent.TargetHumidityLevel);
            potRepository.Update(pot);
            await unitOfWork.CompleteAsync(cancellationToken);
        }
    }
}
