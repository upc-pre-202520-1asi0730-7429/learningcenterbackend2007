using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;

namespace learningcenterplatform.Publishing.Interfaces.REST.Transform;

public static class AddVideoAssetToTutorialCommandFromResourceAssembler
{
    
    public static AddVideoAssetToTutorialCommand ToCommandFromResource(AddVideoAssetToTutorialResource resource, int tutorialId)
    {
        return new AddVideoAssetToTutorialCommand(resource.VideoUrl, tutorialId);
    }
}