using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Shared.Infrastructure.Persistence.EFC.Configuration;
using learningcenterplatform.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace learningcenterplatform.Publishing.Infrastructure.Persistence.EFC.Repositories;

public class CategoryRepository(AppDbContext context) : BaseRepository<Category> (context) , ICategoryRepository;
