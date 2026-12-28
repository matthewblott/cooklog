namespace Cooklog.Features.Recipes;

// using Microsoft.AspNetCore.Antiforgery;
// using Microsoft.AspNetCore.Mvc;
// using RazorSlices;
// using Features.Recipes.Data;
// using Features.Recipes.Data.Entities;
// using Models;
// using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    // routes.MapGet("/todos", Index);
    // routes.MapGet("/todos/new", New);
    // routes.MapPost("/todos", Create);
    // routes.MapGet("/todos/{todoId}", Edit);
    // routes.MapPut("/todos/{todoId}", Update);
    // routes.MapDelete("/todos/{todoId}", Delete);

    // routes.MapGet("/categories", Categories);
    // routes.MapGet("/ingredients", Ingredients);
  }
}
