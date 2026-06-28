using Ignition.Core.Models;
using Ignition.Features.Update;

namespace Ignition.Orchestration;

public class InitWorkflow
{
    private readonly IConfigProvider _configProvider;

    public InitWorkflow(IConfigProvider configProvider)
    {
        _configProvider = configProvider;
    }

    public async Task ExecuteAsync()
    {
        // テンプレートとなる初期設定値を定義
        var defaultConfig = new IgnitionConfig
        {
            GlobalConfigPath = @"\\server\share\ignition_global.ini",
            VersionsPath = @"\\server\share\versions",
            Version = "0.0.0",
            ExecutableName = "App.exe"
        };

        await _configProvider.CreateInitialLocalAsync(defaultConfig);
    }
}