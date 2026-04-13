namespace StudentsMgmt.Auth.Contracts;

public interface IAuthorization
{
    bool ValidateCredentials(string username, string password);
}
