namespace Cooklog.Features.Categories;

using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.Categories.Data;
using Features.Categories.Models;
using Services;

public static partial class Routes
{
  public static void MapRoutes(IEndpointRouteBuilder app)
  {
    var routes = app.MapGroup(string.Empty);
    
    routes.MapGet("/categories", Index);
    routes.MapGet("/categories/new", New);
    routes.MapPost("/categories", Create);
    routes.MapGet("/categories/{categoryId}", Edit);
    routes.MapPut("/categories/{categoryId}", Update);
    routes.MapDelete("/categories/{categoryId}", Delete);
  }

  private static RazorSlice<PagedResult<Category>> Index(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.CategoryRepository.Page(page ?? 1, size ?? 10, orderBy: nameof(Category.CreatedAt), true);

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

    var categoryName = form["CategoryName"].ToString().Trim();

    var category = new Category
    {
      CategoryName = categoryName,
    };

    work.CategoryRepository.Add(category);
    work.Commit();

    return Results.Redirect($"/{user.UserId}/categories");
  }

  private static RazorSlice<EditModel> Edit(
    int categoryId,
    HttpContext context,
    IAntiforgery antiforgery,
    [FromServices] ICooklogDatabase work)
  {
    var category = work.CategoryRepository.Find(categoryId)!;
    var model = new EditModel
    {
      Category = category,
      Tokens = antiforgery.GetAndStoreTokens(context),
    };

    return Views.Edit.Create(model);
  }

  private static IResult Update(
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

    var categoryName = form["CategoryName"].ToString().Trim();
    var createdAt = Convert.ToDateTime(form["CreatedAt"].ToString().Trim());

    var category = new Category
    {
      CategoryId = categoryId,
      CategoryName = categoryName,
      CreatedAt = createdAt, 
      UpdatedAt = DateTime.Now,
    };

    work.CategoryRepository.Update(category);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/categories");
  }

  private static IResult Delete(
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

    work.CategoryRepository.Remove(categoryId);
    work.Commit();
    
    return Results.Redirect($"/{user.UserId}/categories");
  }
}
