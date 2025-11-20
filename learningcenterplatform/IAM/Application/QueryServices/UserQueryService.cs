using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Domain.Model.Queries;
using learningcenterplatform.IAM.Domain.Repositories;
using learningcenterplatform.IAM.Domain.Services;

namespace learningcenterplatform.IAM.Application.QueryServices;

public class UserQueryService(IUserRepository userRepository) : IUserQueryService
{
    public async Task<User?> Handle(GetUserByIdQuery query)
    {
        return await userRepository.FindByIdAsync(query.Id);
    }
    
    public async Task<User?> Handle(GetUserByUsername query)
    {
        return await userRepository.FindByUsernameAsync(query.Username);
    }
    
    public async Task<IEnumerable<User>> Handle(GetAllUsersQuery query)
    {
        return await userRepository.ListAsync();
    }
}