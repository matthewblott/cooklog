namespace Cooklog.Features.RecipeItems;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.RecipeItems.Data;
using Features.RecipeItems.Models;
using Services;

public static partial class Routes
{
  public static string ItemsPath(this HttpContext context)
  {
    var values = context.Request.RouteValues;
    return $"/{values["userId"]}/recipes/{values["recipeId"]}/items";
  }

  public static string RecipePath(this HttpContext context)
  {
    var values = context.Request.RouteValues;
    return $"/{values["userId"]}/recipes/{values["recipeId"]}";
  }

  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup("items");

    routes.MapGet(string.Empty, Index);
    routes.MapGet("/new", New);
    routes.MapPost(string.Empty, Create);
    routes.MapGet("/{recipeItemId:int}", Edit);
    routes.MapPut("/{recipeItemId:int}", Update);
    routes.MapDelete("/{recipeItemId:int}", Delete);
  }

  private static RazorSlice<PagedResult<RecipeItem>> Index(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.RecipeItemRepository.Page(page ?? 1, size ?? 10, orderBy: nameof(RecipeItem.CreatedAt), true);

    return turboFrame is null
      ? Views.Index.Create(model)
      : Views._Frame.Create(model);
  }

  private static RazorSlice<NewModel> New(
    int recipeId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var model = new NewModel
    {
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    model.RecipeItem.RecipeId = recipeId;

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
    var ingredientId = int.Parse(form["IngredientId"].ToString().Trim());
    var quantity = double.TryParse(form["Quantity"].ToString().Trim(), out var q) ? q : (double?)null;
    var unit = form["Unit"].ToString().Trim();

    var recipeItem = new RecipeItem
    {
      RecipeId = recipeId,
      IngredientId = ingredientId,
      Quantity = quantity,
      Unit = string.IsNullOrEmpty(unit) ? null : unit,
    };

    work.RecipeItemRepository.Add(recipeItem);
    work.Commit();

    return Results.Redirect($"{context.ItemsPath()}");
  }

  private static RazorSlice<EditModel> Edit(
    int recipeItemId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var recipeItem = work.RecipeItemRepository.Find(recipeItemId)!;
    var model = new EditModel
    {
      RecipeItem = recipeItem,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
    int recipeItemId,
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
    var ingredientId = int.Parse(form["IngredientId"].ToString().Trim());
    var quantity = double.TryParse(form["Quantity"].ToString().Trim(), out var q) ? q : (double?)null;
    var unit = form["Unit"].ToString().Trim();
    var createdAt = Convert.ToDateTime(form["CreatedAt"].ToString().Trim());

    var recipeItem = new RecipeItem
    {
      RecipeItemId = recipeItemId,
      RecipeId = recipeId,
      IngredientId = ingredientId,
      Quantity = quantity,
      Unit = string.IsNullOrEmpty(unit) ? null : unit,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.RecipeItemRepository.Update(recipeItem);
    work.Commit();
    
    return Results.Redirect($"{context.ItemsPath()}/{recipeItemId}");
  }

  private static IResult Delete(
    int recipeItemId,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.RecipeItemRepository.Remove(recipeItemId);
    work.Commit();
    
    return Results.Redirect($"{context.ItemsPath()}");
  }
}
