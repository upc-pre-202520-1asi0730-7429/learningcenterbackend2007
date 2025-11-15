using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Domain.Model.Queries;

namespace learningcenterplatform.Publishing.Domain.Services;

public interface ICategoryQueryService
{
    Task<Category?> Handle(GetCategoryByIdQuery query);
    
    Task<IEnumerable<Category>> Handle(GetAllCategoriesQuery query);
    
}