using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StudentsMgmt.Auth.Contracts;

namespace StudentsMgmt.Auth.Jwt;

public class JwtAuthorizationFilter : IEndpointFilter
{
    //private readonly IAuthorization _authorization;

    //public JwtAuthorizationFilter(IAuthorization authorization)
    //{
    //    _authorization = authorization;
    //}
    private readonly string _secretKey;

    public JwtAuthorizationFilter(IConfiguration configuration)
    {
        _secretKey = configuration["JWT_SECRET_KEY"] ?? throw new ArgumentNullException("No required JWT_SECRET_KEY");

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
            if (headerValue.Scheme.Equals("Bearer", StringComparison.OrdinalIgnoreCase) && headerValue.Parameter != null)
            {
                var token = headerValue.Parameter;
                if (ValidateTokenCryptographical(token))
                    return await next(context);
                else
                    return Results.Json(new { Error = "Incorrect credentials" }, statusCode: 401);
            }
        }
        catch
        {
            return Results.Json(new { Error = "Incorrect headers." }, statusCode: 400);
        }
        return Results.Json(new { Error = "Incorrect credentials" }, statusCode: 401);
    }

    private bool ValidateTokenCryptographical(string token)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_secretKey);

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out _);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
