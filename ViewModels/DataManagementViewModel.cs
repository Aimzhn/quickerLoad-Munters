using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuickerLoad.Services;
using CommunityToolkit.Mvvm.Input;
using System.Windows.Documents;
using System.Windows.Controls;
using QuickerLoad.Model;
using System.Collections.ObjectModel;
using Microsoft.Win32;
using System.IO.Ports;

namespace QuickerLoad.ViewModels
{
    public partial class DataManagementViewModel : ObservableObject
    {
        private readonly DataService _dataService;
        private readonly IExcelService _excelService;

        [ObservableProperty]
        private DataTable sqliteDataTable;

        public DataManagementViewModel(IExcelService excelService)
        {
            _excelService = excelService;
            _dataService = new DataService();
            SqliteDataTable = new DataTable(); // 初始化数据表
        }

        /// <summary>
        /// 导入数据到DataGrid中
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task Import()
        {
            //SqliteDataTable = await Task.Run(() => _dataService.GetDataTable());
            SqliteDataTable = await Task.Run(() =>
            {
                var dataTable = _dataService.GetDataTable("SerialData");

                // 假设时间列的名称为 "时间"
                foreach (DataRow row in dataTable.Rows)
                {
                    if (DateTime.TryParse(row["时间"].ToString(), out DateTime parsedTime))
                    {
                        row["时间"] = parsedTime.ToString("yyyy-MM-dd HH:mm:ss"); // 转换为24小时制
                    }
                }

                return dataTable;
            });
        }

        /// <summary>
        /// 导出数据到Excel文件
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task ExportToExcel()
        {
            await Task.Run(() =>
            {
                // 模拟从DataGrid获取数据（可以通过绑定或直接访问View层的DataGrid）
                DataTable data = _dataService.GetDataTable("SerialData");

                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    DefaultExt = "xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    _excelService.ExportToExcel(data, saveFileDialog.FileName);
                }
            });
        }

        /// <summary>
        /// 导入Excel文件并显示到DataGrid中
        /// </summary>
        /// <returns></returns>
        [RelayCommand]
        private async Task LoadExcel()
        {
            await Task.Run(() =>
            {
                var openFileDialog = new OpenFileDialog
                {
                    Filter = "Excel Files (*.xlsx)|*.xlsx",
                    Title = "选择 Excel 文件"
                };

                if (openFileDialog.ShowDialog() == true)
                {
                    SqliteDataTable = _excelService.ReadExcelToDataTable(openFileDialog.FileName);
                }
            });
        }

        [RelayCommand]
        private async Task DeleteAll()
        {
            _dataService.DeleteAllData("SerialData");
            await Import();
        }
    }
}