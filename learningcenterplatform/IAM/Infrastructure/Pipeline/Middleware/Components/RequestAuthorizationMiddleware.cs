using learningcenterplatform.IAM.Application.OutBoundServices;
using learningcenterplatform.IAM.Domain.Model.Queries;
using learningcenterplatform.IAM.Domain.Services;
using learningcenterplatform.IAM.Infrastructure.Pipeline.Middleware.Attributes;

namespace learningcenterplatform.IAM.Infrastructure.Pipeline.Middleware.Components;

public class RequestAuthorizationMiddleware(RequestDelegate next)
{
    
    public async Task InvokeAsync(HttpContext context,
        IUserQueryService userQueryService,
        ITokenService tokenService)
    {
        var allowAnonymous = context.Request.HttpContext.GetEndpoint()!.Metadata.Any(m  => m.GetType() == typeof(AllowAnonymousAttribute));

        if (allowAnonymous)
        {
            Console.WriteLine("Skip authorization for this endpoint.");
            await next(context);
            return;
        }

        Console.WriteLine("Authorized for this endpoint.");
        var token = context.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
        
        if (token == null)
            throw new Exception("Null or invalid token");
        
        var userId = await tokenService.ValidateToken(token);
        
        var getUserByIdQuery = new GetUserByIdQuery(userId.Value);
        
        var user = await userQueryService.Handle(getUserByIdQuery);
        
        context.Items["User"] = user;
        
        await next(context);
    }
}