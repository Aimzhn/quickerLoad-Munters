using QuickerLoad.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Extensions.DependencyInjection;

namespace QuickerLoad
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = App.Current.ServiceProvider?.GetService<MainViewModel>();
        }

        private void Window_MouseMove(object sender, MouseEventArgs e)
        {
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // 先关闭主窗口
            this.Close();

            // 彻底退出整个应用程序，包括所有线程
            Environment.Exit(0);

            // 或者使用下面的方式，也可以完全退出
            Application.Current.Shutdown();
        }

        private void ButtonMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void ButtonMaximize_Click(object sender, RoutedEventArgs e)
        {
            if (WindowState == WindowState.Maximized)
            {
                WindowState = WindowState.Normal;
            }
            else
            {
                WindowState = WindowState.Maximized;
            }
        }

        private void Grid_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
            {
                try
                {
                    // 只在Border控件内生效的拖拽操作
                    this.DragMove();
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine("DragMove operation failed: " + ex.Message);
                }
            }
        }
    }
}