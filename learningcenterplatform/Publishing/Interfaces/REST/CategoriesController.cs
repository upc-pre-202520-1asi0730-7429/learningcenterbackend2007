using System.Net.Mime;
using learningcenterplatform.Publishing.Domain.Model.Entities;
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
[SwaggerTag("Available operations for categories endpoint")]
public class CategoriesController(
    ICategoryCommandService categoryCommandService,
    ICategoryQueryService categoryQueryService
    ) : ControllerBase
{

    [HttpPost]
    [SwaggerOperation(
            Summary = "Creates a new category",
            Description = "Creates a new category",
            OperationId = "CreateCategory"
        )
    ]
    [SwaggerResponse(StatusCodes.Status201Created, "The category created successfully", typeof(Category))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request is invalid", typeof(BadRequestObjectResult))]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryResource resource)
    {
        var createCategoryCommand = CreateCategoryCommandFromResourceAssembler.ToCommandFromResource(resource);
        var category = await categoryCommandService.Handle(createCategoryCommand);

        if (category is null) return BadRequest();

        var categoryResource = CategoryResourceFromEntityAssembler.ToResourceFromEntity(category);
        
        return CreatedAtAction(nameof(GetCategoryById), new { categoryId = category.Id }, categoryResource);
    }

    [HttpGet("{categoryId:int}")]
    [SwaggerOperation(
        Summary = "Get All categories",
        Description = "Gets all categories",
        OperationId = "GetAllCategories"
    )]
    [SwaggerResponse(StatusCodes.Status200OK, "All categories", typeof(CategoryResource))]
    [SwaggerResponse(StatusCodes.Status400BadRequest, "The request is invalid", typeof(BadRequestObjectResult))]
    public async Task<IActionResult> GetCategoryById(int categoryId)
    {
        var getCategoryByIdQuery = new GetCategoryByIdQuery(categoryId);
        var category = await categoryQueryService.Handle(getCategoryByIdQuery);
        if (category is null) return NotFound();
        var resource = CategoryResourceFromEntityAssembler.ToResourceFromEntity(category);
        return Ok(resource);
        
    }
    
    [HttpGet]
    [SwaggerOperation(
        Summary = "Get all categories",
        Description = "Gets all categories",
        OperationId = "GetAllCategories"
        )]
    [SwaggerResponse(StatusCodes.Status200OK, "All categories", typeof(CategoryResource))]
    public async Task<IActionResult> GetAllCategories()
    {
        var getAllCategoriesQuery = new GetAllCategoriesQuery();
        var categories = await categoryQueryService.Handle(getAllCategoriesQuery);
        var categoryResources = categories.Select(CategoryResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(categoryResources);
    }
}