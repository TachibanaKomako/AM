using System;
using System.IO;
using System.Text.Json;
using Am.Core.Models;
using Am.Infrastructure.Publishing;
using Am.Infrastructure.Archiving;
using Am.Infrastructure.Uploading;
using Am.Infrastructure.FileManagement;
using Am.Infrastructure.Setup;
using Am.Infrastructure.Configuration;
using Am.Orchestration;

namespace Am;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("引数を指定してください: 'vu' (バージョンアップ), 'i' (初期化), 'c' (設定ファイル生成)");
            return;
        }

        var configPath = "./amconfig.json";
        AmConfig config;

        // 設定ファイルが存在する場合は読み込み、なければデフォルト値を使用
        if (File.Exists(configPath))
        {
            var jsonString = File.ReadAllText(configPath);
            config = JsonSerializer.Deserialize<AmConfig>(jsonString) ?? new AmConfig();
        }
        else
        {
            config = new AmConfig();
        }

        // 依存関係の組み立て (Composition Root)
        var publisher = new PowerShellPublisher(config);
        var zipper = new ZipArchiver(config);
        var uploader = new FileUploader(config);
        var deleter = new FileDeleter(config);
        var configUpdater = new IgnitionConfigUpdater(config);
        var installerCreator = new InstallerCreator(config);
        var bareCreator = new BareCreator(config);
        var amConfigCreator = new AmConfigCreator(config);

        var versionUpWorkflow = new VersionUpWorkflow(publisher, zipper, uploader, deleter, configUpdater);
        var initializeWorkflow = new InitializeWorkflow(installerCreator, bareCreator, versionUpWorkflow);
        var createConfigWorkflow = new CreateConfigWorkflow(amConfigCreator);

        var command = args[0].ToLower();

        try
        {
            if (command == "vu")
            {
                versionUpWorkflow.Execute();
                Console.WriteLine("バージョンアップ処理が完了しました。");
            }
            else if (command == "i")
            {
                initializeWorkflow.Execute();
                Console.WriteLine("初期化処理が完了しました。");
            }
            else if (command == "c")
            {
                createConfigWorkflow.Execute();
                Console.WriteLine("設定ファイル生成処理が完了しました。");
            }
            else
            {
                Console.WriteLine($"不明なコマンドです: {command}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"エラーが発生しました: {ex.Message}");
            Environment.Exit(1);
        }
    }
}