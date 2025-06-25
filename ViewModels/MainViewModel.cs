using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickerLoad.Model;
using QuickerLoad.Services;
using QuickerLoad.Views;
using System.Collections.ObjectModel;
using Microsoft.Extensions.DependencyInjection;

namespace QuickerLoad.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public DataManagementViewModel DataManagementVM { get; }
        public SerialPortViewModel SerialPortVM { get; set; }
        public CA210_4TXX_XXXViewModel CA210_4TXX_XXXVM { get; }

        [ObservableProperty]
        private object currentView;

        [ObservableProperty]
        private string title = "Direct Cooling";

        [ObservableProperty]
        private string? selectedTable;

        [ObservableProperty]
        private ObservableCollection<DataMapping> dataList = new();

        [ObservableProperty]
        private int progress;

        public MainViewModel(
         DataManagementViewModel dataManagementVM,
         SerialPortViewModel _SerialPortVM,
         CA210_4TXX_XXXViewModel ca210_4TXX_XXXViewModel
 )
        {
            DataManagementVM = dataManagementVM;
            SerialPortVM = _SerialPortVM;
            CA210_4TXX_XXXVM = ca210_4TXX_XXXViewModel;

            CurrentView = CA210_4TXX_XXXVM;
        }

        [RelayCommand]
        private void ShowDataManagement()
        {
            CurrentView = DataManagementVM;
        }

        [RelayCommand]
        private void ShowCommunicateManagement()
        {
            CurrentView = SerialPortVM;

            if (CurrentView is SerialPortView view)
            {
                view.DataContext = SerialPortVM;
            }
        }

        [RelayCommand]
        private void CA210_4TXX_XXXView()
        {
            CurrentView = CA210_4TXX_XXXVM;
        }
    }
}