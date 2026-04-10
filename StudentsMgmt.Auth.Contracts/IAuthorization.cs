namespace StudentsMgmt.Auth.Contracts;

public interface IAuthorization
{
    bool ValidateToken(string token);
    bool ValidateCredentials(string username, string password);
}
