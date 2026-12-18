namespace Todos.Features.StaticPages;

using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using RazorSlices;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/", Index);
    app.MapGet("/info", Info);
    app.MapGet("/privacy", Privacy);
    app.MapGet("/support", Support);
    app.MapGet("/terms", Terms);
  }

  private static IResult Index(HttpContext context)
  {
    var user = context.User;

    if(user is null)
    {
      return Slices.StaticPages.Index.Create();
    }
    
    var userValue = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    if(userValue is null)
    {
      return Slices.StaticPages.Index.Create();
    }

    var userId = long.Parse(userValue);

    if(userId == 0)
    {
      return Slices.StaticPages.Index.Create();
    }

    return Results.Redirect($"/{userId}");
  }

  private static IResult Info(HttpContext context)
  {
    var user = context.User;

    if(user is null)
    {
      return Slices.StaticPages.Info.Create();
    }
    
    var userValue = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    
    if(userValue is null)
    {
      return Slices.StaticPages.Info.Create();
    }

    var userId = long.Parse(userValue);

    if(userId == 0)
    {
      return Slices.StaticPages.Info.Create();
    }

    return Results.Redirect($"/{userId}");
  }

  private static RazorSlice Privacy()
  {
    return Slices.StaticPages.Privacy.Create();
  }

  private static RazorSlice Support()
  {
    return Slices.StaticPages.Support.Create();
  }

  private static RazorSlice Terms()
  {
    return Slices.StaticPages.Terms.Create();
  }

}
