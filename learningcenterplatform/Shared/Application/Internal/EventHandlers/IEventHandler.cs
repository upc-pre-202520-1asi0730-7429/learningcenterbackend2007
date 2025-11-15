using learningcenterplatform.Shared.Domain.Model.Events;
using Cortex.Mediator.Notifications;

namespace learningcenterplatform.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
    
}