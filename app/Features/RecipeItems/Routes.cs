namespace Cooklog.Features.RecipeItems;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.RecipeItems.Data;
using Features.RecipeItems.Models;
using Services;
using Cooklog.Features.Ingredients.Data;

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

  // Todo:
  // public record IngredientForm(int RecipeId, int? IngredientId, double? Quantity, string? Unit);
  // app.MapPost("/ingredients", ([FromForm] IngredientForm input)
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

    var recipeId = form.Get<int>("RecipeId");
    var ingredientId = form.Get<int>("IngredientId");
    var quantity = form.Get<double>("Quantity");
    var unit = form.GetString("Unit");
    var ingredientName = form.GetString("IngredientName");

    if(ingredientId == 0)
    {
      var ingredient = new Ingredient { Name = ingredientName, DefaultUnit = unit, };
      var returnValue = work.IngredientRepository.Add(ingredient);
      ingredientId = Convert.ToInt32(returnValue);
    }

    var recipeItem = new RecipeItem
    {
      RecipeId = recipeId,
      IngredientId = ingredientId,
      Quantity = quantity,
      Unit = unit,
    };

    work.RecipeItemRepository.Add(recipeItem);
    work.Commit();

    return Results.Redirect($"{context.ItemsPath()}");
  }

  private static RazorSlice<NewModel> Edit(
    int recipeItemId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var recipeItem = work.RecipeItemRepository.Find(recipeItemId)!;
    var ingredientName = work.IngredientRepository.Find(recipeItem.IngredientId)?.Name ?? string.Empty;

    var model = new NewModel 
    {
      RecipeItem = recipeItem,
      Tokens = antiforgery.GetAndStoreTokens(context),
      IngredientName = ingredientName,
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

    var recipeId = form.Get<int>("RecipeId");
    var ingredientId = form.Get<int>("IngredientId");
    var quantity = form.Get<double>("Quantity");
    var unit = form.GetString("Unit");
    var createdAt = form.Get<DateTime>("CreatedAt"); 

    var recipeItem = new RecipeItem
    {
      RecipeItemId = recipeItemId,
      RecipeId = recipeId,
      IngredientId = ingredientId,
      Quantity = quantity,
      Unit = unit,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.RecipeItemRepository.Update(recipeItem);
    work.Commit();
    
    return Results.Redirect(context.ItemsPath());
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
