using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;
using Microsoft.OpenApi.Extensions;

namespace learningcenterplatform.Publishing.Interfaces.REST.Transform;

public static class TutorialResourceFromEntityAssembler
{
    public static TutorialResource ToResourceFromEntity(Tutorial entity)
    {
        return new TutorialResource(
            entity.Id,
            entity.Title,
            entity.Summary,
            CategoryResourceFromEntityAssembler.ToResourceFromEntity(entity.Category),
            entity.Status.GetDisplayName()
        );
    }
}