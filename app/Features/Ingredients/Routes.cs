namespace Cooklog.Features.Ingredients;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.Ingredients.Data;
using Features.Ingredients.Models;
using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup("ingredients");
    
    routes.MapGet(string.Empty, Index);
    routes.MapGet("/search", Search);
    routes.MapGet("/new", New);
    routes.MapPost(string.Empty, Create);
    routes.MapGet("/{ingredientId:int}", Edit);
    routes.MapPut("/{ingredientId:int}", Update);
    routes.MapDelete("/{ingredientId:int}", Delete);
  }

  private static RazorSlice<PagedResult<Ingredient>> Index(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.IngredientRepository.Page(page ?? 1, size ?? 10, orderBy: nameof(Ingredient.CreatedAt), true);

    return turboFrame is null
      ? Views.Index.Create(model)
      : Views._Frame.Create(model);
  }

  private static RazorSlice<IEnumerable<string>> Search(string? query, [FromServices] ICooklogDatabase work)
  {
    var names = string.IsNullOrWhiteSpace(query)
      ? []
      : work.IngredientRepository.FindByName(query.Trim())
          .Select(ingredient => ingredient.Name);

    return Shared.Views._SearchResults.Create(names);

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

    var name = form["Name"].ToString().Trim();

    var ingredient = new Ingredient
    {
      Name = name,
    };

    work.IngredientRepository.Add(ingredient);
    work.Commit();

    return Results.Redirect($"/{user.UserId}/ingredients");
  }

  private static RazorSlice<EditModel> Edit(
    int ingredientId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var ingredient = work.IngredientRepository.Find(ingredientId)!;
    var model = new EditModel
    {
      Ingredient = ingredient,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
    int ingredientId,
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

    var name = form["Name"].ToString().Trim();
    var createdAt = Convert.ToDateTime(form["CreatedAt"].ToString().Trim());

    var ingredient = new Ingredient
    {
      IngredientId = ingredientId,
      Name = name,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.IngredientRepository.Update(ingredient);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/ingredients");
  }

  private static IResult Delete(
    int ingredientId,
    HttpContext context,
    ICurrentUser user,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    if (!antiforgery.IsRequestValidAsync(context).GetAwaiter().GetResult())
    {
      return Results.BadRequest();
    }

    work.IngredientRepository.Remove(ingredientId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/ingredients");
  }

}


