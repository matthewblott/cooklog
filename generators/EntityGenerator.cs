namespace Cooklog.Generators;

using Microsoft.CodeAnalysis;

// [Generator]
// public sealed class EntityGenerator() : EntityGeneratorBase(new(
//   EntityPrefix: string.Empty, DataNamespace: "Cooklog.Features.Auth.Data"));

[Generator]
public sealed class TodoEntityGenerator() : AuthEntityGeneratorBase("Todo");

[Generator]
public sealed class IngredientEntityGenerator() : AuthEntityGeneratorBase("Ingredient");

[Generator]
public sealed class CategoryEntityGenerator() : AuthEntityGeneratorBase("Category");

[Generator]
public sealed class RecipeEntityGenerator() : AuthEntityGeneratorBase("Recipe");

[Generator]
public sealed class RecipeCategoryEntityGenerator() : AuthEntityGeneratorBase("RecipeCategory");

[Generator]
public sealed class RecipeItemEntityGenerator() : AuthEntityGeneratorBase("RecipeItem");
