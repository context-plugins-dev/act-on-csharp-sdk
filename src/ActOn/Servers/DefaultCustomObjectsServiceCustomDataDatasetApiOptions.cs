using ActOn.Core.Models;

namespace ActOn.Servers;

public class DefaultCustomObjectsServiceCustomDataDatasetApiOptions
{
    public ProductionOptions Production { get; set; } = new();

    internal UrlTemplate Resolve(ServerEnvironment environment, string path) =>
        environment.Match(() => new UrlTemplate(Production.BaseUrl, path, []));

    public class ProductionOptions
    {
        public string BaseUrl { get; set; } = "https://api.actonsoftware.com/custom-objects";
    }
}
