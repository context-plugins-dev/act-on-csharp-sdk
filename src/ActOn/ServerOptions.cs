using ActOn.Servers;

namespace ActOn;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public DefaultCustomObjectsServiceCustomDataDatasetApiOptions DefaultCustomObjectsServiceCustomDataDatasetApi { get; set; } = new();
}
