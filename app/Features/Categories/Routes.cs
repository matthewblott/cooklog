namespace Cooklog.Features.Categories;

// using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Features.Categories.Data;
using Cooklog.Data;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    routes.MapGet("/categories", Index);
    // routes.MapGet("/todos/new", New);
    // routes.MapPost("/todos", Create);
    // routes.MapGet("/todos/{todoId}", Edit);
    // routes.MapPut("/todos/{todoId}", Update);
    // routes.MapDelete("/todos/{todoId}", Delete);
  }

  private static RazorSlice<IEnumerable<Category>> Index(
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.CategoryRepository.All();
    return Views.Index.Create(model);
  }
}
