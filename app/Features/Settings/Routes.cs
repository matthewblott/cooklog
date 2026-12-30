namespace Cooklog.Features.Settings;

using RazorSlices;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/settings", Index);
  }

  private static RazorSlice Index()
  {
    return Views.Index.Create(); 
  }
}
