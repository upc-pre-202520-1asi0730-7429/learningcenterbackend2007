using learningcenterplatform.IAM.Domain.Model.Commands;
using learningcenterplatform.IAM.Interfaces.REST.Resources;

namespace learningcenterplatform.IAM.Interfaces.REST.Transform;

public static class SignUpCommandFromResourceAssembler
{
    public static SignUpCommand ToCommandFromResource(SignUpResource resource)
    {
        return new SignUpCommand(resource.Username, resource.Password);
    }
}