namespace Cooklog.Generators;

using Microsoft.CodeAnalysis;

[Generator]
public sealed class AuthEntityGenerator() : EntityGeneratorBase("Auth");

[Generator]
public sealed class TodoEntityGenerator() : EntityGeneratorBase("Todo");

[Generator]
public sealed class IngredientEntityGenerator() : EntityGeneratorBase("Ingredient");

[Generator]
public sealed class CategoryEntityGenerator() : EntityGeneratorBase("Category");

[Generator]
public sealed class RecipeEntityGenerator() : EntityGeneratorBase("Recipe");

[Generator]
public sealed class RecipeCategoryEntityGenerator() : EntityGeneratorBase("RecipeCategory");

[Generator]
public sealed class RecipeItemEntityGenerator() : EntityGeneratorBase("RecipeItem");
