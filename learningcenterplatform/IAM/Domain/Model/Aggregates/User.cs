using System.Text.Json.Serialization;
namespace learningcenterplatform.IAM.Domain.Model.Aggregates;

public class User(string username,  string passwordHash)
{
    public int Id { get; }
    public string Username { get; private set; } = username;

    public User() : this(string.Empty, string.Empty)
    {
        
    }

    [JsonIgnore] public string PasswordHash { get; private set; } = passwordHash;
    
    public User UpdateUsername(string username)
    {
        Username = username;
        return this;
    }

    public User UpdatePasswordHash(string passwordHash)
    {
        PasswordHash = passwordHash;
        return this;
    }

}