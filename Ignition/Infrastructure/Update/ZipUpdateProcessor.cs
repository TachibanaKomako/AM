using System.IO.Compression;
using Ignition.Features.Update;

namespace Ignition.Infrastructure.Update;

public class ZipUpdateProcessor : IUpdateProcessor
{
    private readonly string _baseDir;

    public ZipUpdateProcessor()
    {
        _baseDir = AppDomain.CurrentDomain.BaseDirectory;
    }

    public async Task<string> DownloadVersionAsync(string remoteVersionsPath, string version)
    {
        var fileName = $"{version}.zip";
        var remoteFilePath = Path.Combine(remoteVersionsPath, fileName);
        
        var localVersionsDir = Path.Combine(_baseDir, "versions_path");
        if (!Directory.Exists(localVersionsDir))
        {
            Directory.CreateDirectory(localVersionsDir);
        }

        var localZipPath = Path.Combine(localVersionsDir, fileName);

        if (!File.Exists(remoteFilePath))
            throw new FileNotFoundException($"指定されたバージョンのファイルがグローバルパスに存在しません: {remoteFilePath}");

        await using var sourceStream = File.OpenRead(remoteFilePath);
        await using var destStream = File.Create(localZipPath);
        await sourceStream.CopyToAsync(destStream);

        return localZipPath;
    }

    public Task CleanAndExtractToSrcAsync(string localZipPath)
    {
        var srcDir = Path.Combine(_baseDir, "src");

        if (Directory.Exists(srcDir))
        {
            Directory.Delete(srcDir, true);
        }
        
        Directory.CreateDirectory(srcDir);
        ZipFile.ExtractToDirectory(localZipPath, srcDir, overwriteFiles: true);

        return Task.CompletedTask;
    }
}