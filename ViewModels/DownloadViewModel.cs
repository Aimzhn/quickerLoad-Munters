using CommunityToolkit.Mvvm.ComponentModel;
using QuickerLoad;
using QuickerLoad.Model;
using QuickerLoad.ViewModels;
using QuickerLoad.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

public partial class DownloadViewModel : ObservableObject
{
    public event Action? DownloadCompleted;

    [ObservableProperty]
    private double downloadProgress;

    private static SerialPortViewModel? port;

    public DownloadViewModel()
    {
        port = App.Current.ServiceProvider?.GetService<SerialPortViewModel>();
    }

    public void StartDownload(List<CA210_4TXX_XXXModel> parameters)
    {
        // 先解绑之前绑定的事件，防止重复
        port.ProgressChanged -= OnProgressChanged;
        port.LogMessage -= OnLogMessage;
        port.DownloadCompleted -= OnDownloadCompleted;

        // 绑定事件
        port.ProgressChanged += OnProgressChanged;
        port.LogMessage += OnLogMessage;
        port.DownloadCompleted += OnDownloadCompleted;

        port.DownloadDataWithProgress(parameters);
    }

    private void OnProgressChanged(double val)
    {
        DownloadProgress = val;
    }

    private void OnLogMessage(string msg)
    {
        AppendLog(msg);
    }

    private void OnDownloadCompleted()
    {
        DownloadCompleted?.Invoke();
    }

    [ObservableProperty]
    private ObservableCollection<string> logMessages = new();

    // SendMessageLog 是 TextBox 的绑定属性
    public string SendMessageLog => string.Join(Environment.NewLine, LogMessages);

    // 向日志中添加新条目
    public void AppendLog(string message)
    {
        App.Current.Dispatcher.Invoke(() =>
        {
            LogMessages.Add($"{DateTime.Now:HH:mm:ss} - {message}");

            // 限制日志数量（可根据需要调整）
            if (LogMessages.Count > 1000)
                LogMessages.RemoveAt(0);

            // 触发滚动到最新项
            if (Application.Current.Windows.OfType<DownloadProgressWindow>().FirstOrDefault() is DownloadProgressWindow window)
            {
                if (window.LogListBox.Items.Count > 0)
                {
                    var lastItem = window.LogListBox.Items[window.LogListBox.Items.Count - 1];
                    window.LogListBox.ScrollIntoView(lastItem);
                }
            }
        });
    }
}