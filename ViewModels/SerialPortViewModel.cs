using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using QuickerLoad.Modlbus.Message;
using System.Collections;
using QuickerLoad.Modlbus;
using System.Data.Entity.Core.Common.EntitySql;
using QuickerLoad.Converter;
using Microsoft.Extensions.DependencyInjection;
using QuickerLoad.Services;
using Newtonsoft.Json.Linq;
using QuickerLoad.Model;
using System.Net.Sockets;
using System.Net;
using System.Collections.ObjectModel;
using DocumentFormat.OpenXml.Drawing;

namespace QuickerLoad.ViewModels
{
    //[INotifyPropertyChanged] //继承引用MVVM模式
    public partial class SerialPortViewModel : ObservableObject
    {
        private SerialPort? serialPort;

        #region 事件定义

        public event Action<double>? ProgressChanged;

        public event Action<string>? LogMessage;

        public event Action? DownloadCompleted;

        #endregion 事件定义

        #region 串口相关属性

        [ObservableProperty]
        private int selectedBaudRate = 9600;

        [ObservableProperty]
        private string? selectedPortName;

        [ObservableProperty]
        private StopBits selectedStopBit = StopBits.Two;

        [ObservableProperty]
        private Parity selectedParity = Parity.None;

        [ObservableProperty]
        private int selectedDataBit = 8;

        [ObservableProperty]
        private int slaveID = 1;

        [ObservableProperty]
        private static string? openClosedState = "Open";

        [ObservableProperty]
        private bool isEnabled = true;

        #endregion 串口相关属性

        #region 可选项集合

        [ObservableProperty]
        public string[]? portNames;

        public int[] BaudRates { get; set; } = { 2400, 4800, 9600, 19200, 28400, 115200 };

        public int[] DataBit { get; } = { 5, 6, 7, 8, 9 };

        public Array? Parities { get; }

        public Array? StopBit { get; }

        #endregion 可选项集合

        /// <summary>
        /// 构造函数
        /// </summary>
        public SerialPortViewModel()
        {
            serialPort = new SerialPort();
            Parities = Enum.GetValues(typeof(Parity));
            StopBit = Enum.GetValues(typeof(StopBits));
            LoadPortNames();
            InitializeDefaultValues();
        }

        private void InitializeDefaultValues()
        {
            if (PortNames?.Length > 0)
            {
                SelectedPortName = PortNames[0];
                serialPort.PortName = SelectedPortName;
            }
        }

        [RelayCommand]
        private void LoadPortNames()
        {
            PortNames = SerialPort.GetPortNames();
        }

        public void DownloadDataWithProgress(List<CA210_4TXX_XXXModel> parameters)
        {
            #region 下载数据

            try
            {
                OpenserialPort();

                if (!serialPort.IsOpen || parameters == null || parameters.Count == 0)
                    return;

                int total = parameters.Count;
                int current = 0;

                var normalParams = parameters
                    .Where(p => !string.IsNullOrEmpty(p.Address))
                    .Where(p =>
                    {
                        ushort addr = Convert.ToUInt16(p.Address, 16);
                        return addr < 0xFD00 || addr > 0xFF04;
                    }).ToList();

                var blockParams = parameters
                    .Where(p => !string.IsNullOrEmpty(p.Address))
                    .Where(p =>
                    {
                        ushort addr = Convert.ToUInt16(p.Address, 16);
                        return addr >= 0xFD00 && addr <= 0xFF04;
                    })
                    .OrderBy(p => Convert.ToUInt16(p.Address, 16))
                    .ToList();

                foreach (var item in normalParams)
                {
                    if (!serialPort.IsOpen)
                    {
                        LogMessage?.Invoke("串口关闭，下载中止。");
                        StopDownload();
                        return;
                    }

                    try
                    {
                        ushort address = Convert.ToUInt16(item.Address, 16);
                        ushort value = (ushort)item.TransmissionValue;

                        byte[] data = MessageGeneration.WriteSendMessage(
                            SlaveID, ModbusParameterDefine.FuctionCode.Write06, address, value);

                        LogMessage?.Invoke($"使用功能码06发送到 {item.Address} ：{BitConverter.ToString(data)}");

                        serialPort.Write(data, 0, data.Length);
                        Thread.Sleep(50);

                        byte[] response = ReceiveResponse();
                        if (!ValidateResponse06(data, response))
                        {
                            LogMessage?.Invoke($"地址 {item.Address} 响应校验失败：{BitConverter.ToString(response)}");
                            LogMessage?.Invoke("下载已停止。");
                            StopDownload();
                            return;
                        }

                        current++;
                        ProgressChanged?.Invoke(current * 100.0 / total);
                    }
                    catch (Exception ex)
                    {
                        LogMessage?.Invoke($"地址 {item.Address} 出错: {ex.Message}");
                        LogMessage?.Invoke("下载已停止。");
                        StopDownload();
                        return;
                    }
                }

                if (blockParams.Count > 0)
                {
                    try
                    {
                        ushort startAddress = Convert.ToUInt16(blockParams.First().Address, 16);
                        List<ushort> values = blockParams.Select(p => (ushort)p.TransmissionValue).ToList();

                        byte[] data = MessageGeneration.MultiWriteSendMessage(
                            SlaveID, ModbusParameterDefine.FuctionCode.Write10, startAddress, values.ToArray());

                        LogMessage?.Invoke($"使用功能码10一次性发送，从地址 {blockParams.First().Address} 共 {values.Count} 项：{BitConverter.ToString(data)}");

                        serialPort.Write(data, 0, data.Length);
                        Thread.Sleep(50);
                        byte[] response = ReceiveResponse();
                        if (!ValidateResponse10(data, response))
                        {
                            LogMessage?.Invoke($"批量写入响应校验失败：{BitConverter.ToString(response)}");
                            LogMessage?.Invoke("下载已停止。");
                            StopDownload();
                            return;
                        }

                        current += blockParams.Count;
                        ProgressChanged?.Invoke(current * 100.0 / total);
                    }
                    catch (Exception ex)
                    {
                        LogMessage?.Invoke($"功能码10写入失败: {ex.Message}");
                        LogMessage?.Invoke("下载已停止。");
                        StopDownload();
                        return;
                    }
                }

                ProgressChanged?.Invoke(100);
                LogMessage?.Invoke("下载完成。");
                DownloadCompleted?.Invoke();
            }
            finally
            {
                StopDownload();
            }

            #endregion 下载数据
        }

        private void StopDownload()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
                OpenClosedState = "Open";
                IsEnabled = true;
                LogMessage?.Invoke("串口已关闭。");
            }
        }

        private byte[] ReceiveResponse()
        {
            try
            {
                serialPort.ReadTimeout = 1000;
                List<byte> buffer = new List<byte>();
                while (serialPort.BytesToRead > 0)
                {
                    buffer.Add((byte)serialPort.ReadByte());
                }
                return buffer.ToArray();
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke($"接收错误：{ex.Message}");
                return new byte[0];
            }
        }

        private bool ValidateResponse06(byte[] sent, byte[] received)
        {
            return sent.SequenceEqual(received);
        }

        private bool ValidateResponse10(byte[] sent, byte[] received)
        {
            if (received.Length < 8) return false;

            // 校验站号、功能码、起始地址高低、数量高低
            return received[0] == sent[0] &&    // Slave Address
                   received[1] == sent[1] &&    // Function Code (0x10)
                   received[2] == sent[2] &&    // Starting Address Hi
                   received[3] == sent[3] &&    // Starting Address Lo
                   received[4] == sent[4] &&    // Quantity Hi
                   received[5] == sent[5];      // Quantity Lo
        }

        #region 串口操作

        [RelayCommand]
        private void OpenserialPort()
        {
            try
            {
                if (serialPort == null) return;

                if (!serialPort.IsOpen)
                {
                    ConfigureSerialPort();
                    serialPort.Open();
                    OpenClosedState = "Closed";
                    IsEnabled = false;
                    LogMessage?.Invoke("串口已打开");
                }
                else
                {
                    serialPort.Close();
                    OpenClosedState = "Open";
                    IsEnabled = true;
                    LogMessage?.Invoke("串口已关闭");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"串口操作失败: {ex.Message}");
                LogMessage?.Invoke($"串口错误: {ex.Message}");
            }
        }

        private void ConfigureSerialPort()
        {
            if (serialPort == null) return;

            serialPort.PortName = SelectedPortName ?? string.Empty;
            serialPort.BaudRate = SelectedBaudRate;
            serialPort.DataBits = SelectedDataBit;
            serialPort.Parity = SelectedParity;
            serialPort.StopBits = SelectedStopBit;
        }

        #endregion 串口操作
    }
}