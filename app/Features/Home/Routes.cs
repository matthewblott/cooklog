namespace Cooklog.Features.Home;

using RazorSlices;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet(string.Empty, Index);
  }

  private static RazorSlice Index()
  {
    return Views.Index.Create();
  }
}

