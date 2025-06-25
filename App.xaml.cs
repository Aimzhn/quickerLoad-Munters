using QuickerLoad.Converter;
using QuickerLoad.Model;
using QuickerLoad.Services;
using QuickerLoad.ViewModels;
using QuickerLoad.Views;
using LiveCharts.Wpf;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Windows;

namespace QuickerLoad
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            ServiceProvider = ConfigureServices();
        }

        /// <summary>
        /// Gets the current <see cref="App"/> instance in use.
        /// </summary>
        public new static App Current => (App)Application.Current;

        /// <summary>
        /// Gets the  <see cref="IServiceProvider"/> instance to resovle application servives.
        /// </summary>
        public IServiceProvider? ServiceProvider { get; }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = ServiceProvider?.GetService<MainWindow>();
            mainWindow?.Show();
            base.OnStartup(e);
        }

        /// <summary>
        /// Configure the services for the applications.
        /// </summary>
        /// <returns></returns>
        private static ServiceProvider ConfigureServices()
        {
            // USE DI CONTAINER
            var serviceCollection = new ServiceCollection();

            //REGISTER WINDOWS
            serviceCollection.AddTransient<MainWindow>();

            //REGISTER SERVICES
            serviceCollection.AddSingleton<IExcelService, ExcelService>();

            //REGISTER VIEW MODELS
            serviceCollection.AddSingleton<MainViewModel>();
            serviceCollection.AddSingleton<DataManagementViewModel>();
            serviceCollection.AddSingleton<CA210_4TXX_XXXViewModel>();
            serviceCollection.AddSingleton<DownloadViewModel>();
            serviceCollection.AddSingleton<SerialPortViewModel>();

            //REGISTER MODELS
            serviceCollection.AddSingleton<CA210_4TXX_XXXModel>();

            //REGISTER CONVERT
            serviceCollection.AddSingleton<TransmissionValueConverter>();
            return serviceCollection.BuildServiceProvider();
        }
    }
}