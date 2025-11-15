using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Shared.Infrastructure.Persistence.EFC.Configuration;
using learningcenterplatform.Shared.Infrastructure.Persistence.EFC.Repositories;
using Microsoft.EntityFrameworkCore;

namespace learningcenterplatform.Publishing.Infrastructure.Persistence.EFC.Repositories;

public class TutorialRepository(AppDbContext context) : BaseRepository<Tutorial>(context), ITutorialRepository
{
    public async Task<IEnumerable<Tutorial>> FindByCategoryIdAsync(int categoryId)
    {
        return await Context.Set<Tutorial>()
            .Include(tutorial => tutorial.Assets)
            .Where(tutorial => tutorial.CategoryId == categoryId)
            .ToListAsync();
    }
    
    public async Task<bool> ExistByTitleAsync(string title)
    {
        return await Context.Set<Tutorial>()
            .AnyAsync(tutorial => tutorial.Title == title);
    }

    public new async Task<Tutorial?> FindByIdAsync(int id)
    {
        return await Context.Set<Tutorial>()
            .Include(tutorial => tutorial.Category)
            .FirstOrDefaultAsync(tutorial => tutorial.Id == id);
    }
    
    public new async Task<IEnumerable<Tutorial>> ListAsync()
    {
        return await Context.Set<Tutorial>()
            .Include(tutorial => tutorial.Category)
            .ToListAsync();
    }
}
