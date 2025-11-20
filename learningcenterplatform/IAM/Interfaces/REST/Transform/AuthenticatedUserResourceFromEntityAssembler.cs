using learningcenterplatform.IAM.Domain.Model.Aggregates;
using learningcenterplatform.IAM.Interfaces.REST.Resources;

namespace learningcenterplatform.IAM.Interfaces.REST.Transform;

public static class AuthenticatedUserResourceFromEntityAssembler
{
    public static AuthenticatedUserResource ToResourceFromEntity(User user, string token)
    {
        return new AuthenticatedUserResource(user.Id, user.Username, token);
    }
}