using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.IO;
using System.Text.Json;
using System.Data;
using System.IO.Ports;
using QuickerLoad.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using QuikerLoad.Helper;
using QuikerLoad.Models;

namespace QuickerLoad.ViewModels
{
    public partial class CA210_4TXX_XXXViewModel : ObservableObject
    {
        [ObservableProperty]
        public static PModels p = new();

        // 添加读取状态属性
        [ObservableProperty]
        private bool _isReading;

        /// <summary>
        /// 节点地址
        /// </summary>
        [ObservableProperty]
        private int node = 1;

        /// <summary>
        /// 寄存器值
        /// </summary>
        [ObservableProperty]
        private ushort _value = 0;

        /// <summary>
        /// 寄存器地址
        /// </summary>
        [ObservableProperty]
        private string register = "1";

        private SerialPortViewModel? _serialPortViewModel;

        public CA210_4TXX_XXXViewModel()
        {
            _serialPortViewModel = App.Current.ServiceProvider?.GetService<SerialPortViewModel>();
            ToggleRecvData();
        }

        private readonly PModels _cachedP = new PModels(); // 缓存完整状态
        private CancellationTokenSource? _cts;

        [RelayCommand]
        private void ToggleRecvData()
        {
            if (_serialPortViewModel == null) return;

            if (!IsReading)
            {
                _serialPortViewModel.OpenserialPort();
                IsReading = true;

                // 创建新的 CancellationTokenSource
                _cts = new CancellationTokenSource();

                // 开始监听
                _ = _serialPortViewModel.StartListeningAsync(model =>
                {
                    // 只更新本帧有效字段，防止覆盖其他字段
                    if (!string.IsNullOrEmpty(model.Temperature) && _cachedP.Temperature != model.Temperature)
                        _cachedP.Temperature = model.Temperature;

                    if (!string.IsNullOrEmpty(model.Humidity) && _cachedP.Humidity != model.Humidity)
                        _cachedP.Humidity = model.Humidity;

                    if (!string.IsNullOrEmpty(model.HumidityRatio) && _cachedP.HumidityRatio != model.HumidityRatio)
                        _cachedP.HumidityRatio = model.HumidityRatio;

                    // 报警字段，只在变化时更新 _cachedP
                    // 报警字段（字符串类型），只更新本帧有效字段，防止覆盖
                    if (!string.IsNullOrEmpty(model.HighTempertaureAlarm) &&
                        _cachedP.HighTempertaureAlarm != model.HighTempertaureAlarm)
                    {
                        _cachedP.HighTempertaureAlarm = model.HighTempertaureAlarm;
                    }

                    if (!string.IsNullOrEmpty(model.HighHumidityAlarm) &&
                        _cachedP.HighHumidityAlarm != model.HighHumidityAlarm)
                    {
                        _cachedP.HighHumidityAlarm = model.HighHumidityAlarm;
                    }

                    if (!string.IsNullOrEmpty(model.HighHumidityRatio) &&
                        _cachedP.HighHumidityRatio != model.HighHumidityRatio)
                    {
                        _cachedP.HighHumidityRatio = model.HighHumidityRatio;
                    }

                    // 一次性刷新 UI
                    P.Temperature = _cachedP.Temperature;
                    P.Humidity = _cachedP.Humidity;
                    P.HumidityRatio = _cachedP.HumidityRatio;
                    P.HighHumidityAlarm = _cachedP.HighHumidityAlarm;
                    P.HighTempertaureAlarm = _cachedP.HighTempertaureAlarm;
                    P.HighHumidityRatio = _cachedP.HighHumidityRatio;
                }, _cts.Token);
            }
            else
            {
                // 停止监听
                _cts?.Cancel();
                _cts = null;
                IsReading = false;
            }
        }
    }
}