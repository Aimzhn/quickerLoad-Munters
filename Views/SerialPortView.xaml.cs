using QuickerLoad.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace QuickerLoad.Views
{
    /// <summary>
    /// Interaction logic for CommunicateManagementView.xaml
    /// </summary>
    public partial class SerialPortView : UserControl
    {
        public SerialPortView()
        {
            InitializeComponent();
            if (App.Current.ServiceProvider != null)
            {
                this.DataContext = App.Current.ServiceProvider?.GetService<SerialPortViewModel>();
            }
            else
            {
                // 处理服务提供者未初始化的情况，例如抛出异常或设置默认值
                throw new InvalidOperationException("App.Current.Services 未初始化");
            }
        }
    }
}