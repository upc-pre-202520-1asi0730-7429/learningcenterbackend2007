using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Queries;
using learningcenterplatform.Shared.Domain.Repositories;

namespace learningcenterplatform.Publishing.Domain.Repositories;

public interface ITutorialRepository : IBaseRepository<Tutorial>
{
    Task<IEnumerable<Tutorial>> FindByCategoryIdAsync(int categoryId);
    
    Task<bool> ExistByTitleAsync(string title);
    
}