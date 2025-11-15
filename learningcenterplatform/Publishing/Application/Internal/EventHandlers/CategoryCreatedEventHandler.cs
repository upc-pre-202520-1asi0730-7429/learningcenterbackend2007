using Humanizer;
using learningcenterplatform.Publishing.Domain.Model.Events;
using learningcenterplatform.Shared.Application.Internal.EventHandlers;

namespace learningcenterplatform.Publishing.Application.Internal.EventHandlers;

public class CategoryCreatedEventHandler : IEventHandler<CategoryCreatedEvent>
{
    public Task Handle(CategoryCreatedEvent domainEvent, CancellationToken cancellationToken)
    {
        return On(domainEvent);
    }

    public static Task On(CategoryCreatedEvent domainEvent)
    {
        Console.WriteLine("Created Category {0}", domainEvent.Name);
        return Task.CompletedTask;
    }
}