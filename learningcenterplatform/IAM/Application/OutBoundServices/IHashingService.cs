namespace learningcenterplatform.IAM.Application.OutBoundServices;

public interface IHashingService
{
    string HashPassword(string password);
    
    bool VerifyPassword(string password, string passwordHash);
    
}