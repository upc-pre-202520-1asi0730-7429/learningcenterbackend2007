using learningcenterplatform.IAM.Domain.Model.Aggregates;

namespace learningcenterplatform.IAM.Application.OutBoundServices;

public interface ITokenService
{
    string GenerateToken(User user);
    
    Task<int?> ValidateToken(string token);
}