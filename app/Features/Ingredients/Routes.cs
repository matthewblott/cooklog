namespace Cooklog.Features.Ingredients;

// using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using RazorSlices;
using Cooklog.Data;
using Features.Ingredients.Data;

public static partial class Routes
{
  private static RazorSlice<IEnumerable<Ingredient>> Ingredients(
    int? page,
    int? size,
    [FromHeader(Name = "Turbo-Frame")] string? turboFrame,
    [FromServices] ICooklogDatabase work)
  {
    var model = work.IngredientRepository.All();
    return Views.Index.Create(model);
  }
}


