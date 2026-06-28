using System.Text.Json;
using Ignition.Core.Models;
using Ignition.Features.Update;

namespace Ignition.Infrastructure.Update;

public class JsonConfigProvider : IConfigProvider
{
    private readonly string _localFilePath;

    public JsonConfigProvider()
    {
        _localFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ignition.ini");
    }

    public async Task<IgnitionConfig> ReadLocalAsync()
    {
        return await ReadAsync(_localFilePath);
    }

    public async Task<IgnitionConfig> ReadGlobalAsync(string globalPath)
    {
        return await ReadAsync(globalPath);
    }

    public async Task OverwriteLocalAsync(IgnitionConfig newConfig)
    {
        var json = JsonSerializer.Serialize(newConfig, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_localFilePath, json);
    }

    public async Task CreateInitialLocalAsync(IgnitionConfig defaultConfig)
    {
        if (File.Exists(_localFilePath))
            throw new InvalidOperationException($"初期化エラー: 設定ファイルは既に存在します。({_localFilePath})");

        await OverwriteLocalAsync(defaultConfig);
    }

    private async Task<IgnitionConfig> ReadAsync(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"設定ファイルが見つかりません: {path}");

        using var stream = File.OpenRead(path);
        var config = await JsonSerializer.DeserializeAsync<IgnitionConfig>(stream);
        
        return config ?? throw new InvalidOperationException($"設定ファイルの解析に失敗しました: {path}");
    }
}