using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Domain.Model.Commands;

namespace learningcenterplatform.IAM.Domain.Services;

public interface IUserCommandService
{
    Task<(User user, string token)> Handle(string username, string passwordHash);
    
    Task Handle(SignUpCommand command);
}