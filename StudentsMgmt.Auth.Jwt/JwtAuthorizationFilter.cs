using Microsoft.AspNetCore.Http;

namespace StudentsMgmt.Auth.Jwt;

public class JwtAuthorizationFilter : IEndpointFilter
{

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        return await next(context);
    }
}
