namespace Cooklog.Features.RecipeCategories;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.RecipeCategories.Data;
using Features.RecipeCategories.Models;
using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    routes.MapGet("/recipe-categories", Index);
    routes.MapGet("/recipe-categories/new", New);
    routes.MapPost("/recipe-categories", Create);
    routes.MapGet("/recipe-categories/{recipeId}/{categoryId}", Edit);
    routes.MapPut("/recipe-categories/{recipeId}/{categoryId}", Update);
    routes.MapDelete("/recipe-categories/{recipeId}/{categoryId}", Delete);
  }

  private static RazorSlice<IEnumerable<RecipeCategory>> Index(
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.RecipeCategoryRepository.All();

    return turboFrame is null
      ? Views.Index.Create(model)
      : Views._Frame.Create(model);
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

    var recipeId = int.Parse(form["RecipeId"].ToString().Trim());
    var categoryId = int.Parse(form["CategoryId"].ToString().Trim());

    work.RecipeCategoryRepository.Add(recipeId, categoryId);
    work.Commit();

    return Results.Redirect($"/{user.UserId}/recipe-categories");
  }

  private static RazorSlice<EditModel> Edit(
    int recipeId,
    int categoryId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var recipeCategory = work.RecipeCategoryRepository.Find(recipeId, categoryId) 
      ?? new RecipeCategory { RecipeId = recipeId, CategoryId = categoryId };
    var model = new EditModel
    {
      RecipeCategory = recipeCategory,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
    int recipeId,
    int categoryId,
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

    var newRecipeId = int.Parse(form["RecipeId"].ToString().Trim());
    var newCategoryId = int.Parse(form["CategoryId"].ToString().Trim());

    work.RecipeCategoryRepository.Remove(recipeId, categoryId);
    work.RecipeCategoryRepository.Add(newRecipeId, newCategoryId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/recipe-categories");
  }

  private static IResult Delete(
    int recipeId,
    int categoryId,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.RecipeCategoryRepository.Remove(recipeId, categoryId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/recipe-categories");
  }
}
