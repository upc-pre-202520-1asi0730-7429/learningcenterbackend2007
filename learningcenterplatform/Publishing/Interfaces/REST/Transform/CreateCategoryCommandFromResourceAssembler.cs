using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;

namespace learningcenterplatform.Publishing.Interfaces.REST.Transform;

public static class CreateCategoryCommandFromResourceAssembler
{
    public static CreateCategoryCommand ToCommandFromResource(CreateCategoryResource resource)
    {
        return new CreateCategoryCommand(resource.Name);
    }

}