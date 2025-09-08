using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using QuickerLoad.Views;

namespace QuikerLoad.Helper
{
    public static class NotificationHelper
    {
        public static void ShowSuccess(string message, string title = "提示", int durationMs = 2000)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var tip = new FancyNotificationWindow(message, title, durationMs);
                tip.Owner = Application.Current.MainWindow;
                tip.Show();
            });
        }
    }
}