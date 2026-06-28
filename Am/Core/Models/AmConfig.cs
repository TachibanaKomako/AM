using System.IO;

namespace Am.Core.Models;

public class AmConfig
{
    // 発行・圧縮関連
    public string PublishCommand { get; set; } = "dotnet publish -c Release -o ./publish_output";
    public string PublishOutputDir { get; set; } = "./publish_output";
    public string ZipFilePath { get; set; } = "./update.zip";
    
    // バージョン・アップロード関連
    public string TargetVersion { get; set; } = "1.0.1";
    public string GlobalVersionsPath { get; set; } = "./shared/versions";
    public string GlobalConfigPath { get; set; } = "./shared/ignition_global.ini";
    public string ExecutableName { get; set; } = "App.exe";

    // セットアップ関連
    public string InstallerOutputPath { get; set; } = "./installer.bat";
    public string BareOutputPath { get; set; } = "./bare_environment";
    public string ConfigOutputPath { get; set; } = "./amconfig.json";

    // インストーラー用変数
    public string InstallerSrcDir { get; set; } = @"C:\Path\To\Source";
    public string InstallerDestDir { get; set; } = @"C:\Path\To\Destination";
    public string InstallerTargetFile { get; set; } = @"C:\Path\To\Destination\myapp.exe";
    public string InstallerIconPath { get; set; } = @"C:\Path\To\Destination\myicon.ico";
    public string InstallerShortcutName { get; set; } = "私のアプリ";
}