using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Publishing.Domain.Services;
using learningcenterplatform.Shared.Domain.Repositories;

namespace learningcenterplatform.Publishing.Application.Internal.CommandServices;

public class TutorialCommandService(ITutorialRepository tutorialRepository,
    ICategoryRepository categoryRepository,
    IUnitOfWork unitOfWork) : ITutorialCommandService
{

    public async Task<Tutorial?> Handle(AddVideoAssetToTutorialCommand command)
    {
        var tutorial = await tutorialRepository.FindByIdAsync(command.TutorialId);
        if (tutorial == null) throw new Exception("Tutorial not found");

        tutorial.AddVideo(command.VideoUrl);
        await unitOfWork.CompleteAsync();
        return tutorial;
    }
    
    public async Task<Tutorial?> Handle(CreateTutorialCommand command)
    {
        var category = await categoryRepository.FindByIdAsync(command.CategoryId);
        if (category == null) throw new Exception("Category not found");

        if (await tutorialRepository.ExistByTitleAsync(command.Title))
            throw new Exception("Tutorial with the same title already exists");
        
        var tutorial = new Tutorial(command);
        
        await tutorialRepository.AddAsync(tutorial);
        await unitOfWork.CompleteAsync();
        tutorial.Category = category;
        return tutorial;
    }

}