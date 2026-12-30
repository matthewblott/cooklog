using System.Data.SQLite;
using Cooklog.Services;
using Cooklog.Data;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
var storageFolder = Path.Combine(solutionFolder, "storage");
var cooklogPath = Path.Combine(storageFolder, "cooklog.sqlite3");
var connStr = $"Data Source={cooklogPath}";
var authPath = Path.Combine(storageFolder, "auth.sqlite3");
var authConnStr = $"Data Source={authPath}";

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<NativeApp>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IAuthDatabase>(_ => new AuthDatabase(new SQLiteConnection(authConnStr)));
builder.Services.AddScoped<ICooklogDatabase>(sp =>
{
  var user = sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.User;
  var userId = user?.GetUserId();
  var path = Path.Combine(storageFolder, "tenants", $"{userId}.sqlite3");
  return new CooklogDatabase(new SQLiteConnection($"Data Source={path};Mode=ReadWrite"));
});
builder.Services.AddSingleton<IEmailService, EmailService>();
builder.Services.AddAuthenticationServices();
builder.Services.AddAuthorizationServices();
builder.Services.AddAntiforgery();

var app = builder.Build();

Asset.Init(app.Environment.WebRootFileProvider, cache: !app.Environment.IsDevelopment());

app.UseHttpMethodOverride(new HttpMethodOverrideOptions { FormFieldName = "_method" });
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.UseStaticFiles(new StaticFileOptions
{
  OnPrepareResponse = ctx =>
  {
    if (ctx.Context.Request.Query.ContainsKey("v"))
      ctx.Context.Response.Headers.CacheControl = "public,max-age=31536000,immutable";
  }
});

var userRoutes = app.MapGroup("{userId:int}")
  .RequireAuthorization()
  .AddEndpointFilter<MatchesSignedInUserFilter>();

userRoutes.MapGet(string.Empty, Cooklog.Slices.Home.Index.Create);

Cooklog.Features.StaticPages.Routes.MapRoutes(app);
Cooklog.Features.Auth.Routes.MapRoutes(app);
Cooklog.Features.Account.Routes.MapRoutes(userRoutes);
Cooklog.Features.Categories.Routes.MapRoutes(userRoutes);
Cooklog.Features.Ingredients.Routes.MapRoutes(userRoutes);
Cooklog.Features.Recipes.Routes.MapRoutes(userRoutes);

var recipeRoutes = userRoutes.MapGroup("recipes/{recipeId:int}");

Cooklog.Features.RecipeItems.Routes.MapRoutes(recipeRoutes);

Cooklog.Features.RecipeCategories.Routes.MapRoutes(userRoutes);
Cooklog.Features.Todos.Routes.MapRoutes(userRoutes);

app.Run();
