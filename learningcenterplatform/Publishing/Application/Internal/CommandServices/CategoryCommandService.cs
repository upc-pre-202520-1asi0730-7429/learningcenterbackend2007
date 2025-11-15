using Cortex.Mediator;
using learningcenterplatform.Publishing.Domain.Model.Commands;
using learningcenterplatform.Publishing.Domain.Model.Entities;
using learningcenterplatform.Publishing.Domain.Model.Events;
using learningcenterplatform.Publishing.Domain.Repositories;
using learningcenterplatform.Publishing.Domain.Services;
using learningcenterplatform.Shared.Domain.Repositories;

namespace learningcenterplatform.Publishing.Application.Internal.CommandServices;

public class CategoryCommandService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMediator domainEventPublisher) : ICategoryCommandService
{
    public async Task<Category> Handle(CreateCategoryCommand command)
    {
        var category = new Category(command);
        await categoryRepository.AddAsync(category);
        await unitOfWork.CompleteAsync();
        
        await domainEventPublisher.PublishAsync(new CategoryCreatedEvent(category.Name));
        
        return category;
         
    }
}