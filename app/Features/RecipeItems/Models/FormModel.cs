namespace Cooklog.Features.RecipeItems.Models;

public record FormModel(int RecipeId, int IngredientId, double Quantity,
  string Unit, string IngredientName);
