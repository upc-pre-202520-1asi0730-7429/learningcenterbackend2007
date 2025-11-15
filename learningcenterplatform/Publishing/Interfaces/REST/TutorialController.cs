using System.Net.Mime;
using learningcenterplatform.Publishing.Domain.Model.Aggregate;
using learningcenterplatform.Publishing.Domain.Model.Queries;
using learningcenterplatform.Publishing.Domain.Services;
using learningcenterplatform.Publishing.Interfaces.REST.Resources;
using learningcenterplatform.Publishing.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace learningcenterplatform.Publishing.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Available operations for tutorial endpoint")]
public class TutorialController(ITutorialQueryService tutorialQueryService,
    ITutorialCommandService tutorialCommandService) : ControllerBase
{

    [HttpPost]
    [SwaggerOperation(
        Summary = "Creates a new tutorial",
            Description = "Creates a new tutorial",
            OperationId = "CreateTutorial"
        )
    ]
    [SwaggerResponse(StatusCodes.Status200OK, "Tutorial created", typeof(Tutorial))]
    [SwaggerResponse(StatusCodes.Status500InternalServerError, "Internal Server Error", typeof(Tutorial))]
    public async Task<IActionResult> CreateTutorial([FromBody] CreateTutorialResource resource)
    {
        var createTutorialCommand = CreateTutorialCommandFromResourceAssembler.ToCommandFromResource(resource);
        var tutorial = await tutorialCommandService.Handle(createTutorialCommand);
        if (tutorial is null) return BadRequest();
        var tutorialResource = TutorialResourceFromEntityAssembler.ToResourceFromEntity(tutorial);
        return CreatedAtAction(nameof(GetTutorialById), new { tutorialId = tutorial.Id }, tutorialResource);
    }

    [HttpGet("{tutorialId:int}")]
    [SwaggerOperation(Summary = "Get tutorial by id",
        Description = "Gets tutorial by id",
        OperationId = "GetTutorialById"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Tutorial retrieved", typeof(Tutorial))]
    [SwaggerResponse(StatusCodes.Status404NotFound, "Tutorial not found", typeof(NotFoundResult))]
    public async Task<IActionResult> GetTutorialById([FromRoute] int tutorialId)
    {
        var tutorial = await tutorialQueryService.Handle(new GetTutorialByIdQuery(tutorialId));
        if (tutorial is null) return NotFound();
        var tutorialResource = TutorialResourceFromEntityAssembler.ToResourceFromEntity(tutorial);
        return Ok(tutorialResource);
    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all tutorials",
        Description = "Gets all tutorials",
        OperationId = "GetAllTutorials"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "All tutorials retrieved", typeof(IEnumerable<Tutorial>))]
    public async Task<IActionResult> GetAllTutorials()
    {
        var getAllTutorialsQuery = new GetAllTutorialsQuery();
        var tutorials = await tutorialQueryService.Handle(getAllTutorialsQuery);
        var tutorialResources = tutorials.Select(TutorialResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(tutorialResources);
    }
    
    [HttpPost("{tutorialId:int}/videos")]
    [SwaggerOperation(
        Summary = "Add video asset to tutorial",
        Description = "Adds a video asset to a tutorial",
        OperationId = "AddVideoAssetToTutorial"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "Video asset added to tutorial", typeof(Tutorial))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The video was not added", typeof(BadRequestObjectResult))]
    public async Task<IActionResult> AddVideoToTutorial([FromBody] AddVideoAssetToTutorialResource resource,
        [FromRoute] int tutorialId)
    {
        var addVideoAssetToTutorialCommand = AddVideoAssetToTutorialCommandFromResourceAssembler
            .ToCommandFromResource(resource, tutorialId);
        var tutorial = await tutorialCommandService.Handle(addVideoAssetToTutorialCommand);
        if (tutorial is null) return BadRequest();
        
        var tutorialResource = TutorialResourceFromEntityAssembler.ToResourceFromEntity(tutorial);
        return CreatedAtAction(nameof(GetTutorialById), new { tutorialId = tutorial.Id }, tutorialResource);
    }
}