-- ==========================================================================
-- +goose Up
-- ==========================================================================

-- To be remmoved!
create table Todos (
  TodoId integer primary key autoincrement,
  Title text not null,
  Details text not null,
  Completed integer not null default 0,
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;
insert into
  Todos (Title, Details)
values
  ('Buy groceries', 'Pick up milk, bread, eggs, fresh vegetables and coffee.'),
  ('Pay electricity bill', 'Check the latest electricity statement and pay the outstanding balance.'),
  ('Clean the kitchen', 'Wipe down worktops, clean the hob and mop the floor.'),
  ('Book dentist appointment', 'Arrange a routine dental check-up for next month.'),
  ('Fix garden gate', 'Tighten the hinges and replace the broken latch.'),
  ('Renew car insurance', 'Compare renewal quotes and arrange a new policy before the current one expires.'),
  ('Organise desk', 'Sort through paperwork, tidy cables and clear unnecessary items.'),
  ('Water the plants', 'Water the indoor plants and check whether the garden needs watering.'),
  ('Back up laptop', 'Run a full backup of important documents, photos and project files.'),
  ('Read a book', 'Spend at least thirty minutes reading before going to bed.'),
  ('Arrange weekend trip', 'Research somewhere interesting to visit and book accommodation if necessary.'),
  ('Update personal website', 'Review the homepage, update the portfolio and check all links are working.');

create table Ingredients (
  IngredientId integer primary key,
  Name text not null unique collate nocase,
  DefaultUnit text not null collate nocase, 
  CreatedAt text not null default current_timestamp,
  UpdatedAt text not null default current_timestamp
) strict;
insert into Ingredients (Name, DefaultUnit) values
  ('Flour', 'grams'),
  ('Sugar', 'grams'),
  ('Salt', 'grams'),
  ('Black Pepper', 'grams'),
  ('Olive Oil', 'millilitres'),
  ('Butter', 'grams'),
  ('Milk', 'millilitres'),
  ('Eggs', 'pieces'),
  ('Rice', 'grams'),
  ('Pasta', 'grams'),
  ('Potatoes', 'pieces'),
  ('Onions', 'pieces'),
  ('Garlic', 'cloves'),
  ('Tomatoes', 'pieces'),
  ('Carrots', 'pieces'),
  ('Chicken', 'grams'),
  ('Beef', 'grams'),
  ('Vegetable Stock', 'millilitres'),
  ('Lemon', 'pieces'),
  ('Cheese', 'grams');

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
  Unit text not null collate nocase, 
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

-- To be remmoved!
drop table if exists Todos;

drop table if exists RecipeCategories;
drop table if exists Categories;
drop index if exists RecipeItemsIngredientId;
drop index if exists RecipeItemsRecipeId;
drop table if exists RecipeItems;
drop table if exists Recipes;
drop table if exists Ingredients;
