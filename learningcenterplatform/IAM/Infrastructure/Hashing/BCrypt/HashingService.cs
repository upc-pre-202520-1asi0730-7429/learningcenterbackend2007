using learningcenterplatform.IAM.Application.OutBoundServices;
using BCryptNet = BCrypt.Net.BCrypt;

namespace learningcenterplatform.IAM.Infrastructure.Hashing.BCrypt;

public class HashingService : IHashingService
{
    public string HashPassword(string password)
    {
        return BCryptNet.HashPassword(password);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
         return BCryptNet.Verify(password, passwordHash);
    }
}