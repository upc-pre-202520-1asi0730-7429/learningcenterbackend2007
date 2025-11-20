using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Interfaces.REST.Resources;

namespace learningcenterplatform.IAM.Interfaces.REST.Transform;

public static class UserResourceFromEntityAssembler
{
    public static UserResource ToResourceFromEntity(User user)
    {
        return new UserResource(user.Id, user.Username);
        
    }
}