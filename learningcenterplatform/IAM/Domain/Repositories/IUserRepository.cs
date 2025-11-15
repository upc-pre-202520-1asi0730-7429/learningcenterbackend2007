using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.Shared.Domain.Repositories;

namespace learningcenterplatform.IAM.Domain.Repositories;

public interface IUserRepository : IBaseRepository<User>
{
    
    Task<User?> FindByUsernameAsync(string username);
    
    bool ExistsByUsername(string username);
}