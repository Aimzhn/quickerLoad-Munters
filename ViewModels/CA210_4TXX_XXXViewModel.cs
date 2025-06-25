using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using QuickerLoad.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Text.Json;
using QuickerLoad.Services;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using System.Data;
using System.IO.Ports;
using QuickerLoad.Views;
using Microsoft.Extensions.DependencyInjection;

namespace QuickerLoad.ViewModels
{
    public partial class CA210_4TXX_XXXViewModel : ObservableObject
    {
        private string? _selectedTable;

        [ObservableProperty]
        private CA210_4TXX_XXXModel? _selectedParameter;

        private static DownloadViewModel? downloadVM;

        public CA210_4TXX_XXXViewModel()
        {
            dataService.CreateTable();
            LoadConfig();
            if (!string.IsNullOrEmpty(_lastFilePath) && File.Exists(_lastFilePath))
            {
                LoadJsonFile(_lastFilePath);
            }
            LoadTableNames();
            downloadVM = App.Current.ServiceProvider?.GetService<DownloadViewModel>();
        }

        // 选中的表名
        public string? SelectedTable
        {
            get => _selectedTable;
            set => SetProperty(ref _selectedTable, value);
        }

        // 创建 DataService 实例
        private DataService dataService = new();

        private List<string> _availableTableNames = new();

        public List<string> AvailableTableNames
        {
            get => _availableTableNames;
            set
            {
                if (_availableTableNames != value)
                {
                    _availableTableNames = value;
                    OnPropertyChanged(nameof(AvailableTableNames)); // 手动触发 UI 更新
                }
            }
        }

        private const string ConfigPath = "config.json";
        private string? _lastFilePath;

        [ObservableProperty]
        private ObservableCollection<CA210_4TXX_XXXModel> parameters = new ObservableCollection<CA210_4TXX_XXXModel>();

        // 加载所有数据表名
        private void LoadTableNames()
        {
            var tables = dataService.GetAllTableNames();
            AvailableTableNames = tables; // 赋值时会触发 OnPropertyChanged

            if (AvailableTableNames.Count == 0)
            {
                MessageBox.Show("数据库中没有数据表！");
            }
        }

        private void LoadConfig()
        {
            if (File.Exists(ConfigPath))
            {
                try
                {
                    var config = JsonSerializer.Deserialize<Dictionary<string, object>>(File.ReadAllText(ConfigPath));
                    if (config != null)
                    {
                        if (config.TryGetValue("LastFilePath", out var path))
                        {
                            _lastFilePath = path?.ToString();
                        }
                    }
                }
                catch
                {
                    // 忽略读取失败
                }
            }
        }

        [RelayCommand]
        private void LoadJson()
        {
            var dialog = new Microsoft.Win32.OpenFileDialog
            {
                Filter = "JSON文件 (*.json)|*.json",
                Title = "选择参数配置文件"
            };

            if (dialog.ShowDialog() == true)
            {
                _lastFilePath = dialog.FileName;
                SaveConfig(); // 保存路径到 config.json
                LoadJsonFile(_lastFilePath); // 选完就加载
            }
        }

        [RelayCommand]
        private async Task InsatllDatabaseAsync()
        {
            await dataService.InstallNewDatabaseAsync();
        }

        private void SaveConfig()
        {
            try
            {
                var config = new Dictionary<string, object>
                {
                    ["LastFilePath"] = _lastFilePath ?? string.Empty
                };

                File.WriteAllText(ConfigPath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // 写入失败可忽略，也可以添加日志或提示
            }
        }

        private void LoadJsonFile(string filePath)
        {
            try
            {
                var json = File.ReadAllText(filePath);
                var parametersList = JsonSerializer.Deserialize<List<CA210_4TXX_XXXModel>>(json); // 反序列化为 List<Parameter>

                Parameters.Clear(); // 清空当前的参数集合
                foreach (var item in parametersList)
                {
                    item.Address = CalculateAddress(item.FunctionCode); // 计算地址
                    item.TransmissionValue = (int)(item.TransmissionFactor * item.SetValue);
                    Parameters.Add(item); // 添加新的参数
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载失败: {ex.Message}");
            }
        }

        [RelayCommand]
        private void LoadTableFromDatabase(string selectedTable)
        {
            if (string.IsNullOrWhiteSpace(selectedTable))
            {
                MessageBox.Show("请选择一个表！");
                return;
            }

            // 使用更健壮的比较方式（忽略大小写和前后空格）
            var matchedTable = AvailableTableNames.FirstOrDefault(
                t => t.Equals(selectedTable.Trim(), StringComparison.OrdinalIgnoreCase));

            if (matchedTable == null)
            {
                MessageBox.Show($"无效的表名！可用的表有: {string.Join(", ", AvailableTableNames)}");
                return;
            }
            var dataTable = dataService.GetDataTable(matchedTable);
            // 清空旧数据
            Parameters.Clear();

            // 遍历DataTable每一行
            foreach (DataRow row in dataTable.Rows)
            {
                var model = new CA210_4TXX_XXXModel
                {
                    FunctionCode = row["FunctionCode"]?.ToString(),
                    SetValue = row["SetValue"] != DBNull.Value ? Convert.ToDouble(row["SetValue"]) : 0.0,
                    TransmissionFactor = row["TransmissionFactor"] != DBNull.Value ? Convert.ToInt32(row["TransmissionFactor"]) : 0,
                    Description = row["Description"]?.ToString(),
                    Address = row["Address"]?.ToString(),
                    TransmissionValue = row["TransmissionValue"] != DBNull.Value ? Convert.ToInt32(row["TransmissionValue"]) : 0
                };

                Parameters.Add(model);
            }
            MessageBox.Show("电机参数加载完成，请烧录！");
        }

        [RelayCommand]
        private void SaveToDatabase(string selectedTable)
        {
            try
            {
                // 弹出输入框，获取管理员密码
                if (!PromptForAdminPassword())
                {
                    MessageBox.Show("密码错误！操作被取消。");
                    return;
                }

                //弹出输入框，获取用户输入的表名
                string tableName = PromptForTableName(selectedTable);

                if (string.IsNullOrWhiteSpace(tableName))
                {
                    MessageBox.Show("请输入电机型号！");
                    return;
                }
                foreach (var item in Parameters)
                {
                    item.TransmissionValue = (int)(item.TransmissionFactor * item.SetValue);
                }
                // 调用保存方法，传入表名
                dataService.SaveParameters(new List<CA210_4TXX_XXXModel>(Parameters), tableName);
                MessageBox.Show("保存到数据库成功！");
                LoadTableNames();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存失败: {ex.Message}");
            }
        }

        [RelayCommand]
        private void Download()
        {
            if (downloadVM == null)
            {
                // downloadVM = new DownloadViewModel();
                // 绑定事件
                downloadVM.DownloadCompleted += () =>
                {
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show("下载完成，可以关闭窗口查看日志。");
                    });
                };
            }

            var progressWindow = new DownloadProgressWindow
            {
                DataContext = downloadVM,
                Owner = Application.Current.MainWindow
            };

            progressWindow.Show();
            foreach (var item in Parameters)
            {
                item.TransmissionValue = (int)(item.TransmissionFactor * item.SetValue);
            }
            Task.Run(() =>
            {
                downloadVM.StartDownload(new List<CA210_4TXX_XXXModel>(Parameters));
            });
        }

        // 显示输入框并获取表名
        private string PromptForTableName(string MotorName)
        {
            // 使用一个标准的输入框（也可以自定义输入框样式）
            string tableName = Microsoft.VisualBasic.Interaction.InputBox("请输入电机型号:", "电机型号输入", MotorName);

            return tableName;
        }

        // 计算地址：FunctionCode 前两位为十六进制，高字节，后两位为十进制，转换为十六进制低字节
        private string CalculateAddress(string functionCode)
        {
            string highByteHex = functionCode.Substring(0, 2); // 高字节（十六进制）
            int lowByteDecimal = int.Parse(functionCode.Substring(3, 2)); // 低字节（十进制）
            string lowByteHex = lowByteDecimal.ToString("X2"); // 低字节转换为十六进制

            return highByteHex + lowByteHex;
        }

        // 显示输入框并获取管理员密码
        private bool PromptForAdminPassword()
        {
            // 弹出密码输入框，用户输入密码
            string enteredPassword = Microsoft.VisualBasic.Interaction.InputBox("请输入管理员密码:", "管理员验证", "");

            // 假设密码是 "admin123"，可以根据实际需求修改密码
            string correctPassword = "essent-admin";

            // 验证密码是否正确
            return enteredPassword == correctPassword;
        }
    }
}