namespace Cooklog.Features.Recipes;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.Recipes.Data;
using Features.Recipes.Models;
using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    routes.MapGet("/recipes", Index);
    routes.MapGet("/recipes/search", Search);
    routes.MapGet("/recipes/new", New);
    routes.MapPost("/recipes", Create);
    routes.MapGet("/recipes/{recipeId}", Edit);
    routes.MapPut("/recipes/{recipeId}", Update);
    routes.MapDelete("/recipes/{recipeId}", Delete);
  }

  private static RazorSlice<PagedResult<Recipe>> Index(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.RecipeRepository.Page(page ?? 1, size ?? 10, orderBy: nameof(Recipe.CreatedAt), true);

    return turboFrame is null
      ? Views.Index.Create(model)
      : Views._Frame.Create(model);
  }

  private static RazorSlice<IEnumerable<Recipe>> Search(string? query, [FromServices] ICooklogDatabase work)
  {
    var recipes = string.IsNullOrWhiteSpace(query)
      ? []
      : work.RecipeRepository.FindByName(query.Trim());

    return Views._SearchResults.Create(recipes);
  }

  private static RazorSlice<NewModel> New(
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var model = new NewModel
    {
      Tokens = antiforgery.GetAndStoreTokens(context),
    };
    return Views.New.Create(model);
  }

  private static IResult Create(
    IFormCollection form,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var recipeName = form["RecipeName"].ToString().Trim();
    var servings = int.TryParse(form["Servings"].ToString().Trim(), out var s) ? s : (int?)null;
    var method = form["Method"].ToString().Trim();
    var notes = form["Notes"].ToString().Trim();

    var recipe = new Recipe
    {
      RecipeName = recipeName,
      Servings = servings,
      Method = method,
      Notes = string.IsNullOrEmpty(notes) ? null : notes,
    };

    work.RecipeRepository.Add(recipe);
    work.Commit();

    return Results.Redirect($"/{user.UserId}/recipes");
  }

  private static RazorSlice<EditModel> Edit(
    int recipeId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var recipe = work.RecipeRepository.Find(recipeId)!;
    var model = new EditModel
    {
      Recipe = recipe,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
    int recipeId,
    IFormCollection form,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    var recipeName = form["RecipeName"].ToString().Trim();
    var servings = int.TryParse(form["Servings"].ToString().Trim(), out var s) ? s : (int?)null;
    var method = form["Method"].ToString().Trim();
    var notes = form["Notes"].ToString().Trim();
    var createdAt = Convert.ToDateTime(form["CreatedAt"].ToString().Trim());

    var recipe = new Recipe
    {
      RecipeId = recipeId,
      RecipeName = recipeName,
      Servings = servings,
      Method = method,
      Notes = string.IsNullOrEmpty(notes) ? null : notes,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.RecipeRepository.Update(recipe);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/recipes");
  }

  private static IResult Delete(
    int recipeId,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.RecipeRepository.Remove(recipeId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/recipes");
  }
}
