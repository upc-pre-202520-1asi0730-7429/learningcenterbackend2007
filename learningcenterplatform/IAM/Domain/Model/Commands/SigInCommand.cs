namespace learningcenterplatform.IAM.Domain.Model.Commands;

public record SigInCommand(string UserName, string PasswordHash);