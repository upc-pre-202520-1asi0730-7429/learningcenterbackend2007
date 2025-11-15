using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Domain.Model.Aggregate;
namespace learningcenterplatform.Publishing.Domain.Services;

public interface ITutorialCommandService
{
    
    Task<Tutorial?> Handle(AddVideoAssetToTutorialCommand command);
    
    Task<Tutorial?> Handle(CreateTutorialCommand command);
}