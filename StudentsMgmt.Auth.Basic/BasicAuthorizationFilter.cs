using StudentsMgmt.Auth.Contracts;
using Microsoft.AspNetCore.Http;
using System.Net.Http.Headers;
using System.Text;
namespace StudentsMgmt.Auth.Basic;

public class BasicAuthorizationFilter : IEndpointFilter
{
    private readonly IAuthorization _authorization;
    public BasicAuthorizationFilter(IAuthorization authorization)
    {
        _authorization = authorization;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.HttpContext.Request;

        if (!request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            return Results.Json(new { Error = "Authorization header is required!" }, statusCode: 401);
        }

        try
        {
            var headerValue = AuthenticationHeaderValue.Parse(authHeader.ToString());
            if (headerValue.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase) && headerValue.Parameter != null)
            {
                var convertedCredentialsBytes = Convert.FromBase64String(headerValue.Parameter);
                var credentials = Encoding.UTF8.GetString(convertedCredentialsBytes).Split(':', 2);
                if (credentials.Length == 2)
                {
                    var username = credentials[0];
                    var password = credentials[1];
                    if (_authorization.ValidateCredentials(username, password))
                    {
                        return await next(context);
                    }
                    else
                        return Results.Json(new { Error = "Incorrect credentials" }, statusCode: 401);
                }
                return Results.Json(new { Error = "Incorrect credentials" }, statusCode: 401);
            }
        }
        catch
        {
            return Results.Json(new { Error = "Incorrect headers." }, statusCode: 400);
        }
        return Results.Json(new { Error = "Incorrect credentials" }, statusCode: 401);
    }
}
