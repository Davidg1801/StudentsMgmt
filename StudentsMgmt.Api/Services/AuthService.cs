using StudentsMgmt.Auth.Contracts;

namespace StudentsMgmt.Api.Services;

public class AuthService : IAuthorization
{
    public bool ValidateCredentials(string username, string password)
    {
        return (username == "admin" && password == "admin");
    }

    public bool ValidateToken(string token)
    {
        return true;
    }
}
