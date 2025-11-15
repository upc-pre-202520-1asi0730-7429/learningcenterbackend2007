using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Domain.Model.Queries;

namespace learningcenterplatform.IAM.Domain.Services;

public interface IUserQueryService
{
    Task<User?> Handle(GetUserByIdQuery query);
    
    Task<IEnumerable<User>> Handle(GetAllUsersQuery query);
    
    Task<User?> Handle(GetUserByUsername query);
}