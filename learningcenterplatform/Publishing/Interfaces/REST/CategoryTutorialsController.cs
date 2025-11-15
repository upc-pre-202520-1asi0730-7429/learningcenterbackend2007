using System.Net.Mime;
using learningcenterplatform.Publishing.Domain.Model.Queries;
using learningcenterplatform.Publishing.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;
using learningcenterplatform.Publishing.Interfaces.REST.Transform;

namespace learningcenterplatform.Publishing.Interfaces.REST;
[ApiController]
[Route("api/v1/categories/{categoryId:int}/tutorials")]
[Produces(MediaTypeNames.Application.Json )]
[Tags("Categories Tutorials")]
public class CategoryTutorialsController(ITutorialQueryService tutorialQueryService) : ControllerBase 
{
    [HttpGet]
    [SwaggerOperation(
        Summary = "Gets all tutorials for the given category.",
        Description = "Gets all tutorials for the given category.",
        OperationId = "GetTutorialsByCategoryId"
        )]
    [SwaggerResponse(StatusCodes.Status200OK, "Tutorials retrieved successfully.")]
    public async Task<IActionResult> GetTutorialsByCategoryId( int categoryId)
    {
        var getTutorialsByCategoryIdQuery = new GetAllTutorialsByCategoryIdQuery(categoryId);
        var tutorials = await tutorialQueryService.Handle(getTutorialsByCategoryIdQuery);
        var tutorialResources = tutorials.Select(TutorialResourceFromEntityAssembler.ToResourceFromEntity);
        // Implementation goes here
        return new OkResult();
    }
}