namespace Cooklog.Generators;

public sealed record GeneratorOptions(string EntityPrefix, string DataNamespace)
{
  public string GeneratorsNamespace => "Cooklog.Generators";
  public string EntitiesNamespace => $"{DataNamespace}.Entities";
  public string RepositoriesNamespace => $"{DataNamespace}.Repositories";
  public string ImplementationsNamespace => $"{RepositoriesNamespace}.Implementations";
}
