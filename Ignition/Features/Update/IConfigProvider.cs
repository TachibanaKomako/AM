using Ignition.Core.Models;

namespace Ignition.Features.Update;

public interface IConfigProvider
{
    Task<IgnitionConfig> ReadLocalAsync();
    Task<IgnitionConfig> ReadGlobalAsync(string globalPath);
    Task OverwriteLocalAsync(IgnitionConfig newConfig);
    Task CreateInitialLocalAsync(IgnitionConfig defaultConfig);
}