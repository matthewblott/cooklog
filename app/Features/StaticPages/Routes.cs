namespace Todos.Features.StaticPages;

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

  private static RazorSlice Index()
  {
    return Slices.StaticPages.Index.Create();
  }

  private static RazorSlice Info()
  {
    return Slices.StaticPages.Info.Create();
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
