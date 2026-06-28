using System;
using System.IO;
using Am.Core.Models;
using Am.Features.Setup;

namespace Am.Infrastructure.Setup;

public class InstallerCreator : IInstallerCreator
{
    private readonly AmConfig _config;

    public InstallerCreator(AmConfig config)
    {
        _config = config;
    }

    public void CreateInstaller()
    {
        Console.WriteLine("インストーラー(bat)を作成します...");

        var batchContent = $"""
        @echo off
        setlocal
        chcp 65001 > nul

        rem ==================================================
        rem ⑤ 各種パスと変数の指定
        rem ==================================================
        set "SRC_DIR={_config.InstallerSrcDir}"
        set "DEST_DIR={_config.InstallerDestDir}"
        set "TARGET_FILE={_config.InstallerTargetFile}"
        set "ICON_PATH={_config.InstallerIconPath}"
        set "SHORTCUT_NAME={_config.InstallerShortcutName}"

        rem ==================================================
        rem ① 事前準備：コピー先ディレクトリの作成とクリーンアップ
        rem ==================================================
        if not exist "%DEST_DIR%" (
            echo コピー先ディレクトリが存在しないため、新規作成します...
            mkdir "%DEST_DIR%"
        ) else (
            echo コピー先の古いファイルを削除しています...
            del /Q /F "%DEST_DIR%\*.*" >nul 2>&1
        )

        rem ==================================================
        rem ① データのコピー
        rem ==================================================
        echo データをコピーしています...
        xcopy "%SRC_DIR%\*" "%DEST_DIR%\" /E /I /Y

        if %errorlevel% neq 0 (
            echo コピーに失敗しました。パスや権限を確認してください。
            pause
            exit /b
        )

        rem ==================================================
        rem ②, ③, ④ PowerShellを利用したショートカットの作成
        rem ==================================================
        echo ショートカットを作成しています...

        set "PS_CMD=$ws = New-Object -ComObject WScript.Shell; $desktop = [Environment]::GetFolderPath('Desktop'); $shortcut = $ws.CreateShortcut(\"$desktop\%SHORTCUT_NAME%.lnk\"); $shortcut.TargetPath = '%TARGET_FILE%'; $shortcut.IconLocation = '%ICON_PATH%'; $shortcut.Save()"

        powershell -NoProfile -ExecutionPolicy Bypass -Command "%PS_CMD%"

        if %errorlevel% neq 0 (
            echo ショートカットの作成に失敗しました。
            pause
            exit /b
        )

        echo.
        echo 全ての処理が完了しました。
        pause
        """;

        File.WriteAllText(_config.InstallerOutputPath, batchContent);
    }
}