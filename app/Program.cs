using System.Data.SQLite;
using Todos.Features.Todos.Data;
using Todos.Services;
using IAuthUnitOfWork = Todos.Features.Auth.Data.IUnitOfWork;
using AuthUnitOfWork = Todos.Features.Auth.Data.UnitOfWork;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddOpenApi();

var solutionFolder = Directory.GetParent(Directory.GetCurrentDirectory())!.FullName;
var storageFolder = Path.Combine(solutionFolder, "storage");
var todosPath = Path.Combine(storageFolder, "todos.sqlite3");
var connStr = $"Data Source={todosPath}";
var authPath = Path.Combine(storageFolder, "auth.sqlite3");
var authConnStr = $"Data Source={authPath}";

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<NativeApp>();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();
builder.Services.AddScoped<IAuthUnitOfWork>(_ => new AuthUnitOfWork(new SQLiteConnection(authConnStr)));
builder.Services.AddScoped<IUnitOfWork>(sp =>
{
  var user = sp.GetRequiredService<IHttpContextAccessor>().HttpContext?.User;
  var userId = user?.GetUserId();
  var path = Path.Combine(storageFolder, "tenants", $"{userId}.sqlite3");
  return new UnitOfWork(new SQLiteConnection($"Data Source={path};Mode=ReadWrite"));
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
userRoutes.MapGet(string.Empty, Todos.Slices.Home.Index.Create);

Todos.Features.StaticPages.Routes.MapRoutes(app);
Todos.Features.Auth.Routes.MapRoutes(app);
Todos.Features.Account.Routes.MapRoutes(userRoutes);
Todos.Features.Todos.Routes.MapRoutes(userRoutes);

app.Run();
