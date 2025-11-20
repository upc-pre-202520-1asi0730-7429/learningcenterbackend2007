using learningcenterplatform.IAM.Domain.Model.Aggregates;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc;
namespace learningcenterplatform.IAM.Infrastructure.Pipeline.Middleware.Attributes;

[AttributeUsage( AttributeTargets.Class |AttributeTargets.Method)]
public class AuthorizeAttribute : Attribute, IAuthorizationFilter
{
    
    public void OnAuthorization(AuthorizationFilterContext context)
    {
        var allowAnonymous = context.ActionDescriptor.EndpointMetadata.OfType<AllowAnonymousAttribute>().Any();

        if (allowAnonymous)
        {
            Console.WriteLine("Skip authorization for this endpoint.");
            return;
        }
        
        var user = (User?)context.HttpContext.Items["User"];
        if (user == null) 
        {
            context.Result = new UnauthorizedResult();
        }
        
    }
}