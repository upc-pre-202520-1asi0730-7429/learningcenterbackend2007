using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;

namespace learningcenterplatform.Publishing.Interfaces.REST.Transform;

public static class CategoryResourceFromEntityAssembler
{
    public static CategoryResource ToResourceFromEntity(Category category)
    {
        return new CategoryResource(category.Id, category.Name);
    }
    
    
}