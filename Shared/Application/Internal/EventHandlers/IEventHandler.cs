using Cortex.Mediator.Notifications;
using eb12258u20241d958.API.Shared.Domain.Model.Events;

namespace eb12258u20241d958.API.Shared.Application.Internal.EventHandlers;

/// <summary>Marks a class as an event handler for a given <typeparamref name="TEvent" />.</summary>
/// <remarks>Kevin Lopez</remarks>
public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}
