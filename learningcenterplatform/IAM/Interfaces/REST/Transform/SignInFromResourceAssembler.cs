using learningcenterplatform.IAM.Domain.Model.Commands;
using learningcenterplatform.IAM.Interfaces.REST.Resources;

namespace learningcenterplatform.IAM.Interfaces.REST.Transform;

public static class SignInFromResourceAssembler
{
    public static SigInCommand ToCommandFromResource(SignInResource resource)
    {
        return new SigInCommand(resource.Username, resource.Password);
    }
}