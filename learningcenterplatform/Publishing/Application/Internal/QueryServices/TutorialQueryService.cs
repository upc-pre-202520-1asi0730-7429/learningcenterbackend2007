using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Queries;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Publishing.Domain.Services;

namespace learningcenterplatform.Publishing.Application.Internal.QueryServices;

public class TutorialQueryService(ITutorialRepository tutorialRepository) : ITutorialQueryService
{
    public async Task<Tutorial?> Handle(GetTutorialByIdQuery query)
    {
        return await tutorialRepository.FindByIdAsync(query.TutorialId);
    }
    
    public async Task<IEnumerable<Tutorial>> Handle(GetAllTutorialsQuery query)
    {
        return await tutorialRepository.ListAsync();
    }
    
    public async Task<IEnumerable<Tutorial>> Handle(GetAllTutorialsByCategoryIdQuery query)
    {
        return await tutorialRepository.FindByCategoryIdAsync(query.CategoryId);
    }
}