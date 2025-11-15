using learningcenterplatform.IAM.Infrastructure.Tokens.JWT.Configuration;
using Microsoft.Extensions.Options;

namespace learningcenterplatform.IAM.Infrastructure.Tokens.JWT.Services;

public class TokenService(IOptions<TokenSettings> tokenSettings) : ITokenService
{
    private readonly TokenSettings _tokenSettings = tokenSettings.Value;
    
}