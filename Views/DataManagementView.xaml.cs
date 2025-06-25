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
using QuickerLoad.Services;

namespace QuickerLoad.Views
{
    /// <summary>
    /// Interaction logic for DataManagement.xaml
    /// </summary>
    public partial class DataManagementView : UserControl
    {
        private readonly DataService _dataService = new();

        public DataManagementView()
        {
            InitializeComponent();
            this.DataContext = App.Current.ServiceProvider?.GetService<DataManagementViewModel>();
        }
    }
}