namespace Ignition.Features.Update;

public interface IUpdateProcessor
{
    Task<string> DownloadVersionAsync(string remoteVersionsPath, string version);
    Task CleanAndExtractToSrcAsync(string localZipPath);
}