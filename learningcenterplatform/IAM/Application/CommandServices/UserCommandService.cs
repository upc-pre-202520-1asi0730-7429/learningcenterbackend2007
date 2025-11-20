using learningcenterplatform.IAM.Application.OutBoundServices;
using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Domain.Model.Commands;
using learningcenterplatform.IAM.Domain.Repositories;
using learningcenterplatform.IAM.Domain.Services;
using learningcenterplatform.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace learningcenterplatform.IAM.Application.CommandServices;

public class UserCommandService(IUserRepository userRepository,
    ITokenService tokenService,
    IHashingService hashingService,
    IUnitOfWork unitOfWork) : IUserCommandService
{
    public async Task Handle(SignUpCommand command)
    {
        if (userRepository.ExistsByUsername(command.UserName))
            throw new Exception($"Username {command.UserName} already exists.");
        
        var hashedPassword = hashingService.HashPassword(command.Password);
        var user = new User(command.UserName, hashedPassword);

        try
        {
            await userRepository.AddAsync(user);
            await unitOfWork.CompleteAsync();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw new Exception($"Failed to add user {command.UserName}. {e.Message}");
        }
    }
    
    public async Task<(User user, string token)> Handle(SigInCommand command)
    {
         var user = await userRepository.FindByUsernameAsync(command.UserName);
         if (user == null || !hashingService.VerifyPassword(command.PasswordHash, user.PasswordHash))
             throw new Exception("Invalid username or password.");
     
         var token = tokenService.GenerateToken(user);
         return (user, token);
    }
}