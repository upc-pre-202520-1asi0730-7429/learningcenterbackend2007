using System.Net.Mime;
using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Domain.Model.Queries;
using learningcenterplatform.IAM.Domain.Services;
using learningcenterplatform.IAM.Infrastructure.Pipeline.Middleware.Attributes;
using learningcenterplatform.IAM.Interfaces.REST.Resources;
using learningcenterplatform.IAM.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace learningcenterplatform.IAM.Interfaces.REST;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("User Endpoints")]
public class UserController(IUserQueryService userQueryService) : ControllerBase
{
    [HttpGet("{id}")]
    [SwaggerOperation(
        Summary = "Get User by Id",
        Description = "Gets a user by their unique identifier.",
        OperationId = "GetUserById"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "User was found", typeof(UserResource))]
    public async Task<IActionResult> GetUserById(int id)
    {
        var getUserByIdQuery = new GetUserByIdQuery(id);
        var user = await userQueryService.Handle(getUserByIdQuery);
        var userResource = UserResourceFromEntityAssembler.ToResourceFromEntity(user!); 
        return Ok(userResource);

    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Get All Users",
        Description = "Get All users",
        OperationId = "GetAllUsers")
    ]
    [SwaggerResponse(StatusCodes.Status200OK, "Users were found", typeof(IEnumerable<UserResource>))]
    public async Task<IActionResult> GetAllUsers()
    {
        var getAllUsersQuery = new GetAllUsersQuery();
        var users = await userQueryService.Handle(getAllUsersQuery);
        var userResources = users.Select(UserResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(userResources);
    }
    
}