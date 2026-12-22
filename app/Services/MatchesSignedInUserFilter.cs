namespace Cooklog.Services;

using System.Security.Claims;

public class MatchesSignedInUserFilter : IEndpointFilter
{
  public async ValueTask<object?> InvokeAsync(
    EndpointFilterInvocationContext context,
    EndpointFilterDelegate next)
  {
    var http = context.HttpContext;
    var routeUserId = http.GetRouteValue("userId") as string;
    var claimUserId = http.User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (!int.TryParse(routeUserId, out var routeId) ||
      !int.TryParse(claimUserId, out var claimId) ||
      routeId != claimId)
    {
      return Results.Forbid();
    }

    return await next(context);
  }
}
