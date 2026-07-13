using LetPot.Platform.u20241d958.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace LetPot.Platform.u20241d958.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
}