using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;

namespace learningcenterplatform.Publishing.Interfaces.REST.Transform;

public static class CreateTutorialCommandFromResourceAssembler
{
    public static CreateTutorialCommand ToCommandFromResource(CreateTutorialResource resource)
    {
        return new CreateTutorialCommand(resource.Title, resource.Summary, resource.CategoryId);
        
    }
}