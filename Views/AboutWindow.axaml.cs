using System;
using System.Diagnostics;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Gatesenman.Shared;
using WinVM.Services;

namespace WinVM.Views;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
        VersionText.Text = $"版本 {HyperVService.AppVersion}" + (Elevation.IsElevated ? " · 管理员" : "");
        StoreText.Text = HyperVService.DefaultStorePath;
        LogText.Text = Log.FilePath;
    }

    private void OnOk(object? sender, RoutedEventArgs e) => Close();
    private void OnOpenLogs(object? sender, RoutedEventArgs e) => Elevation.OpenFolder(Log.Directory);

    private async void OnCheckUpdate(object? sender, RoutedEventArgs e)
    {
        try
        {
            UpdateStatus.Text = "正在检查更新…";
            var info = await GitHubReleaseUpdate.CheckForUpdateAsync("gatesenman", "winvm", HyperVService.AppVersion);
            UpdateStatus.Text = info.Message;
            if (info.Available)
            {
                var url = info.DownloadUrl ?? info.ReleaseUrl;
                if (!string.IsNullOrEmpty(url))
                    Process.Start(new ProcessStartInfo(url!) { UseShellExecute = true });
            }
        }
        catch (Exception ex)
        {
            UpdateStatus.Text = "检查更新失败：" + ex.Message;
        }
    }

    private void OnOpenRelease(object? sender, RoutedEventArgs e)
    {
        Process.Start(new ProcessStartInfo("https://github.com/gatesenman/winvm/releases/latest") { UseShellExecute = true });
    }
}
