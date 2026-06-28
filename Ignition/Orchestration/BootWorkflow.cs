using Ignition.Features.Update;

namespace Ignition.Orchestration;

public class BootWorkflow
{
    private readonly IConfigProvider _configProvider;
    private readonly IUpdateProcessor _updateProcessor;
    private readonly IAppLauncher _appLauncher;

    public BootWorkflow(
        IConfigProvider configProvider, 
        IUpdateProcessor updateProcessor, 
        IAppLauncher appLauncher)
    {
        _configProvider = configProvider;
        _updateProcessor = updateProcessor;
        _appLauncher = appLauncher;
    }

    public async Task ExecuteAsync()
    {
        var localConfig = await _configProvider.ReadLocalAsync();
        
        // 修正: 変更されたプロパティ名 (GlobalConfigPath) を参照
        var globalConfig = await _configProvider.ReadGlobalAsync(localConfig.GlobalConfigPath);

        if (localConfig.Version != globalConfig.Version)
        {
            var downloadedZipPath = await _updateProcessor.DownloadVersionAsync(globalConfig.VersionsPath, globalConfig.Version);
            await _updateProcessor.CleanAndExtractToSrcAsync(downloadedZipPath);
            await _configProvider.OverwriteLocalAsync(globalConfig);
        }

        _appLauncher.Launch(globalConfig.ExecutableName);
    }
}