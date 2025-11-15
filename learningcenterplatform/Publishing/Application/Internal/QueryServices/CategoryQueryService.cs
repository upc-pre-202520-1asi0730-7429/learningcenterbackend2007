using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Domain.Model.Queries;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Publishing.Domain.Services;

namespace learningcenterplatform.Publishing.Application.Internal.QueryServices;

public class CategoryQueryService(ICategoryRepository categoryRepository) : ICategoryQueryService
{
    
    public async Task<Category?> Handle(GetCategoryByIdQuery query)
    {
        return await categoryRepository.FindByIdAsync(query.CategoryId);
    }
    
    public async Task<IEnumerable<Category>> Handle(GetAllCategoriesQuery query)
    {
        return await categoryRepository.ListAsync();
    }
}