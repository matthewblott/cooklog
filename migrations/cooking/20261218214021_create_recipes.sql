-- ==========================================================================
-- +goose Up
-- ==========================================================================

create table Ingredients (
  IngredientId integer primary key,
  Name text not null unique collate nocase,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;

create table Recipes (
  RecipeId integer primary key,
  RecipeName text not null unique collate nocase,
  Servings integer,
  Method text not null default '',
  Notes text,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;

create table RecipeItems (
  RecipeItemId integer primary key,
  RecipeId integer not null references Recipes(RecipeId) on delete cascade,
  IngredientId integer not null references Ingredients(IngredientId) on delete restrict,
  Quantity real,
  Unit text,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;

create index RecipeItemsRecipeId on RecipeItems(RecipeId);
create index RecipeItemsIngredientId on RecipeItems(IngredientId);

create table Categories (
  CategoryId integer primary key,
  CategoryName text not null unique collate nocase,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;

create table RecipeCategories (
  RecipeId integer not null references Recipes(RecipeId) on delete cascade,
  CategoryId integer not null references Categories(CategoryId) on delete cascade,
  primary key (RecipeId, CategoryId)
) strict, without rowid;


-- ==========================================================================
-- +goose Down
-- ==========================================================================

drop table if exists RecipeCategories;
drop table if exists Categories;
drop index if exists RecipeItemsIngredientId;
drop index if exists RecipeItemsRecipeId;
drop table if exists RecipeItems;
drop table if exists Recipes;
drop table if exists Ingredients;
