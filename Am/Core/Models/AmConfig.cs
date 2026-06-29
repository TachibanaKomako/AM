using System.IO;

namespace Am.Core.Models;

public class AmConfig
{
    public string InstallUrl { get; set; } = "";
    public const string IgnitionExeName = "Ignition.exe";
    public const string IconFileName = "icon.ico";
    // 発行・圧縮関連
    public string PublishCommand { get; set; } = "dotnet publish -c Release -o ./publish_output";
    public string PublishOutputDir { get; set; } = "./publish_output";
    public string ZipFilePath { get; set; } = "./update.zip";
    public string IconFilePath { get; set; } = "./icon.ico";
    // バージョン・アップロード関連
    public string TargetVersion { get; set; } = "1.0.0";
    public string GlobalVersionsPath => Path.Combine(InstallUrl, "versions");
    public string GlobalConfigPath => Path.Combine(InstallUrl, "ignition_global.ini");
    public string ExecutableName { get; set; } = "App.exe";
    public string AppName { get; set; } = "App";
    // セットアップ関連
    public string InstallerOutputPath { get; set; } = "installer.bat";
    public string BareOutputPath => Path.Combine(InstallUrl, "app");
    public string BareOutputIconPath => Path.Combine(BareOutputPath, IconFileName);
    public string BareOutputIgnitionExePath => Path.Combine(BareOutputPath, IgnitionExeName);
    public string BareOutputIgnitionConfigPath => Path.Combine(BareOutputPath, "ignition.ini");

    // インストーラー用変数
    public string InstallerSrcDir => BareOutputPath;
    public string InstallerDestDir => Path.Combine("C:\\app", AppName);
    public string InstallerTargetFile => Path.Combine(InstallerDestDir, IgnitionExeName);
    public string InstallerIconPath => Path.Combine(InstallerDestDir, IconFileName);
    public string InstallerShortcutName { get; set; } = "私のアプリ";
}