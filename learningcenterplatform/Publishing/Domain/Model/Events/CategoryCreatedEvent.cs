using learningcenterplatform.Shared.Domain.Model.Events;
namespace learningcenterplatform.Publishing.Domain.Model.Events;

public class CategoryCreatedEvent(string name) : IEvent
{
    public string Name { get; } = name;
}