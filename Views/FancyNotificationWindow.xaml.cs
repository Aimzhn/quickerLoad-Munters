using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace QuickerLoad.Views
{
    /// <summary>
    /// Interaction logic for FancyNotificationWindow.xaml
    /// </summary>
    public partial class FancyNotificationWindow : Window
    {
        private readonly int _duration;

        public FancyNotificationWindow(string message, string title = "提示", int duration = 2000)
        {
            InitializeComponent();
            TitleBlock.Text = title;
            MessageBlock.Text = message;
            _duration = duration;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 获取当前鼠标屏幕位置
            Point mousePos = System.Windows.Input.Mouse.GetPosition(null);
            Point screenPos = Application.Current.MainWindow.PointToScreen(mousePos);

            // 获取 DPI 缩放因子
            Matrix transform = PresentationSource.FromVisual(this)?.CompositionTarget?.TransformFromDevice ?? Matrix.Identity;
            Point wpfPos = transform.Transform(screenPos);

            // 设置偏移显示在鼠标右下角
            const int offsetX = 10;
            const int offsetY = 10;

            this.Left = wpfPos.X + offsetX;
            this.Top = wpfPos.Y + offsetY;

            // 防止弹窗出屏幕外
            var workArea = SystemParameters.WorkArea;
            if (this.Left + this.Width > workArea.Right)
                this.Left = workArea.Right - this.Width;
            if (this.Top + this.Height > workArea.Bottom)
                this.Top = workArea.Bottom - this.Height;

            // 自动关闭
            DispatcherTimer timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(_duration)
            };
            timer.Tick += (_, __) =>
            {
                timer.Stop();
                this.Close();
            };
            timer.Start();
        }
    }
}