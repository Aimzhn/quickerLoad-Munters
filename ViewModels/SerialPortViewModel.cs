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
using Microsoft.Extensions.DependencyInjection;
using System.Net.Sockets;
using System.Net;
using System.Collections.ObjectModel;
using QuickerLoad.Converter;
using QuikerLoad.Helper;
using QuikerLoad.Models;
using static QuickerLoad.Modlbus.ModbusParameterDefine;
using System.Diagnostics;
using QuikerLoad.Converter;

namespace QuickerLoad.ViewModels
{
    //[INotifyPropertyChanged]
    public partial class SerialPortViewModel : ObservableObject
    {
        private SerialPort? serialPort;

        #region 串口相关属性

        [ObservableProperty]
        private int selectedBaudRate = 19200;

        [ObservableProperty]
        private string? selectedPortName;

        [ObservableProperty]
        private StopBits selectedStopBit = StopBits.One;

        [ObservableProperty]
        private Parity selectedParity = Parity.None;

        [ObservableProperty]
        private int selectedDataBit = 8;

        [ObservableProperty]
        private int slaveID = 1;

        [ObservableProperty]
        private static string? isOpen = "Open";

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
            //if (PortNames?.Length > 0)
            //{
            //    SelectedPortName = PortNames[0];
            //    if (serialPort != null)
            //        serialPort.PortName = SelectedPortName;
            //}
        }

        [RelayCommand]
        private void LoadPortNames()
        {
            PortNames = SerialPort.GetPortNames();
        }

        #region 串口操作

        [RelayCommand]
        public void OpenserialPort()
        {
            try
            {
                if (serialPort == null) return;

                if (!serialPort.IsOpen)
                {
                    ConfigureSerialPort();
                    serialPort.Open();
                    IsOpen = "Closed";
                    IsEnabled = false;
                    //NotificationHelper.ShowSuccess("串口已经打开", "提示", 1000);
                }
                else
                {
                    serialPort.Close();
                    IsOpen = "Open";
                    IsEnabled = true;
                    // NotificationHelper.ShowSuccess("串口已经关闭", "提示", 1000);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"串口操作失败: {ex.Message}");
            }
        }

        private void ConfigureSerialPort()
        {
            if (serialPort == null) return;

            serialPort.PortName = "COM7";
            serialPort.BaudRate = SelectedBaudRate;
            serialPort.DataBits = SelectedDataBit;
            serialPort.Parity = SelectedParity;
            serialPort.StopBits = SelectedStopBit;
        }

        #endregion 串口操作

        private readonly SemaphoreSlim _mutex = new(1, 1);

        #region 读写寄存器

        public async Task<bool> ReadSingleRegister(int address, int _node)
        {
            try
            {
                if (serialPort == null)
                {
                    NotificationHelper.ShowSuccess("串口未初始化", "错误提示");
                    return false;
                }

                if (!serialPort.IsOpen)
                {
                    NotificationHelper.ShowSuccess("请先打开串口", "错误提示");
                    return false;
                }
                return await Task.Run(async () =>
                {
                    try
                    {
                        serialPort.DiscardInBuffer();
                        serialPort.DiscardOutBuffer();

                        byte[] writeMessage = MessageGeneration.ReadSendMessage(
                            _node,
                            ModbusParameterDefine.FuctionCode.Read03,
                            (ushort)address,
                            1);

                        if (writeMessage == null)
                            return false;

                        serialPort.Write(writeMessage, 0, writeMessage.Length);

                        int timeout = 1000;
                        int elapsed = 0;
                        int pollingInterval = 50;

                        while (serialPort.BytesToRead < 7 && elapsed < timeout)
                        {
                            await Task.Delay(pollingInterval);
                            elapsed += pollingInterval;
                        }

                        if (serialPort.BytesToRead >= 7)
                        {
                            byte[] receiveBuffer = new byte[serialPort.BytesToRead];
                            serialPort.Read(receiveBuffer, 0, receiveBuffer.Length);

                            byte[] messageCheckSum = MessageCheck.CRC16(
                                receiveBuffer.Take(receiveBuffer.Length - 2).ToArray());

                            if (messageCheckSum.SequenceEqual(receiveBuffer.Skip(receiveBuffer.Length - 2).Take(2)) && receiveBuffer[1] == (byte)ModbusParameterDefine.FuctionCode.Read03)
                            {
                                NotificationHelper.ShowSuccess("读取成功", "成功提示");
                                return true;
                            }
                        }
                        return false;
                    }
                    catch (Exception ex)
                    {
                        NotificationHelper.ShowSuccess(ex.Message, "出错");
                        return false;
                    }
                });
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> WriteSingleRegister(int node, int address, ushort value)
        {
            await _mutex.WaitAsync();
            try
            {
                if (serialPort == null)
                {
                    NotificationHelper.ShowSuccess("串口未初始化", "错误提示");
                    return false;
                }

                if (!serialPort.IsOpen)
                {
                    NotificationHelper.ShowSuccess("请先打开串口", "错误提示");
                    return false;
                }

                return await Task.Run(async () =>
                {
                    try
                    {
                        byte[] writeMessage = MessageGeneration.WriteSendMessage(
                            node,
                            ModbusParameterDefine.FuctionCode.Write06,
                            (ushort)address,
                            value);

                        if (writeMessage == null)
                        {
                            NotificationHelper.ShowSuccess("生成消息失败", "错误提示");
                            return false;
                        }

                        serialPort.DiscardInBuffer();
                        serialPort.DiscardOutBuffer();
                        serialPort.Write(writeMessage, 0, writeMessage.Length);

                        int timeout = 1000;
                        int elapsed = 0;
                        int pollingInterval = 50;

                        while (serialPort.BytesToRead < 8 && elapsed < timeout)
                        {
                            await Task.Delay(pollingInterval);
                            elapsed += pollingInterval;
                        }

                        if (serialPort.BytesToRead >= 8)
                        {
                            byte[] receiveBuffer = new byte[serialPort.BytesToRead];
                            serialPort.Read(receiveBuffer, 0, receiveBuffer.Length);

                            byte[] messageCheckSum = MessageCheck.CRC16(
                                receiveBuffer.Take(receiveBuffer.Length - 2).ToArray());

                            if (messageCheckSum.SequenceEqual(receiveBuffer.Skip(receiveBuffer.Length - 2).Take(2)) &&
                                ValidateResponse06(writeMessage, receiveBuffer))
                            {
                                NotificationHelper.ShowSuccess("写入成功", "成功提示");
                                return true;
                            }
                        }

                        NotificationHelper.ShowSuccess("接收响应失败或超时", "错误提示");
                        return false;
                    }
                    catch (Exception ex)
                    {
                        NotificationHelper.ShowSuccess($"写入失败: {ex.Message}", "错误提示");
                        return false;
                    }
                });
            }
            finally
            {
                _mutex.Release();
            }
        }

        private static bool ValidateResponse06(byte[] sent, byte[] received)
        {
            return sent.SequenceEqual(received);
        }

        #endregion 读写寄存器

        private CancellationTokenSource? _cts;

        public void StopListening()
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null;
            }
        }

        public async Task StartListeningAsync(Action<PModels> onDataReceived, CancellationToken token)
        {
            if (serialPort == null || !serialPort.IsOpen) return;

            List<byte> recvBuffer = new();
            DateTime lastReceiveTime = DateTime.Now;

            await Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        // 读取串口数据
                        if (serialPort.BytesToRead > 0)
                        {
                            int bytesToRead = serialPort.BytesToRead;
                            byte[] buffer = new byte[bytesToRead];
                            int bytesRead = serialPort.Read(buffer, 0, bytesToRead);

                            if (bytesRead > 0)
                            {
                                recvBuffer.AddRange(buffer.Take(bytesRead));
                                lastReceiveTime = DateTime.Now;
                            }
                        }

                        // 处理接收缓冲区
                        if (recvBuffer.Count > 0)
                        {
                            int bitsPerChar = 10; // 8N1
                            double charTimeMs = (bitsPerChar * 1000.0) / serialPort.BaudRate;
                            double frameTimeoutMs = charTimeMs * 3.5;

                            if ((DateTime.Now - lastReceiveTime).TotalMilliseconds > frameTimeoutMs)
                            {
                                byte[] frame = recvBuffer.ToArray();
                                recvBuffer.Clear();

                                if (frame.Length >= 5)
                                {
                                    // CRC 校验
                                    byte[] crc = MessageCheck.CRC16(frame.Take(frame.Length - 2).ToArray());
                                    if (crc.SequenceEqual(frame.Skip(frame.Length - 2)) && frame[0] == 05)
                                    {
                                        var model = new PModels();
                                        ParseResponse(frame, model);

                                        onDataReceived?.Invoke(model);

                                        try
                                        {
                                            if (serialPort.IsOpen)
                                            {
                                                byte[] response = BuildModbusResponse(frame);
                                                if (response != null && response.Length > 0)
                                                {
                                                    serialPort.Write(response, 0, response.Length);
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            // 记录发送异常，但不中断主循环
                                            Debug.WriteLine($"发送响应异常: {ex.Message}");
                                        }
                                    }
                                }
                            }
                        }

                        await Task.Delay(5, token);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                    catch (Exception ex)
                    {
                        // 使用更合适的日志记录方式，避免频繁弹窗
                        Debug.WriteLine($"接收异常: {ex.Message}");

                        // 可选：在严重错误时清理缓冲区
                        recvBuffer.Clear();

                        // 短暂延迟后继续，避免快速循环中的异常风暴
                        await Task.Delay(100);
                    }
                }
            }, token);
        }

        /// <summary>
        /// 生成 Modbus RTU 响应
        /// </summary>
        private byte[] BuildModbusResponse(byte[] request)
        {
            if (request == null || request.Length < 8)
                return null;

            byte slaveId = request[0];
            byte functionCode = request[1];

            try
            {
                switch (functionCode)
                {
                    case 0x05: // 写单个线圈
                        {
                            if (request.Length < 8) return null;

                            // 请求: [Slave][05][AddrHi][AddrLo][ValueHi][ValueLo][CRCLo][CRCHi]
                            // 响应: 与请求帧前 6 字节相同 + CRC
                            byte[] resp = new byte[6];
                            Array.Copy(request, 0, resp, 0, 6);
                            byte[] crc = MessageCheck.CRC16(resp);
                            return resp.Concat(crc).ToArray(); // 8 字节
                        }

                    case 0x10: // 写多个寄存器
                        {
                            if (request.Length < 11) return null;

                            // 请求: [Slave][10][AddrHi][AddrLo][RegCountHi][RegCountLo][ByteCount][Data...][CRCLo][CRCHi]
                            // 响应: [Slave][10][AddrHi][AddrLo][RegCountHi][RegCountLo][CRCLo][CRCHi]
                            byte[] resp = new byte[6];
                            resp[0] = slaveId;
                            resp[1] = 0x10;
                            resp[2] = request[2]; // 起始地址高
                            resp[3] = request[3]; // 起始地址低
                            resp[4] = request[4]; // 寄存器数量高
                            resp[5] = request[5]; // 寄存器数量低

                            byte[] crc = MessageCheck.CRC16(resp);
                            return resp.Concat(crc).ToArray(); // 8 字节
                        }

                    default:
                        return null; // 不支持的功能码
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"构建响应异常: {ex.Message}");
                return null;
            }
        }

        #region 解析方法

        private void ParseResponse(byte[] frame, PModels model)
        {
            if (frame.Length < 3) return;

            byte functionCode = frame[1];

            switch (functionCode)
            {
                case 0x05:
                    ParseForceSingleCoil(frame, model);
                    break;

                case 0x10:
                    ParseWriteRegistersWithFloat(frame, model);
                    break;

                default:
                    break;
            }
        }

        private void ParseForceSingleCoil(byte[] buffer, PModels model)
        {
            if (buffer.Length < 8) return;

            ushort coilAddress = (ushort)((buffer[2] << 8) | buffer[3]);
            ushort value = (ushort)((buffer[4] << 8) | buffer[5]);
            string state = (value == 0xFF00) ? "报警" : "正常"; // "true" = 报警, "false" = 正常

            switch (coilAddress)
            {
                case 0x0000: model.HighTempertaureAlarm = state; break;
                case 0x0001: model.HighHumidityAlarm = state; break;
                case 0x0002: model.HighHumidityRatio = state; break;
                default: break;
            }
        }

        /// <summary>
        /// 从字节数组（Modbus 报文）解析出单精度浮点数（支持 word-swap）
        /// srcIndex 表示 float 数据在 src 中的起始索引（例如 frame 中通常是 7）
        /// swapWords: true 表示把两个寄存器交换（C D A B）再解析（常用）
        /// </summary>
        private static float ParseModbusFloat(byte[] src, int srcIndex = 0, bool swapWords = true)
        {
            if (src == null || srcIndex + 4 > src.Length) return 0f;

            // 取出原始 4 字节（A B C D）
            byte[] tmp = new byte[4];
            Array.Copy(src, srcIndex, tmp, 0, 4);

            // 目标顺序：如果需要 word-swap => C D A B
            byte[] ordered = new byte[4];
            if (swapWords)
            {
                ordered[0] = tmp[2];
                ordered[1] = tmp[3];
                ordered[2] = tmp[0];
                ordered[3] = tmp[1];
            }
            else
            {
                ordered = tmp; // 保持 A B C D
            }

            // BitConverter.ToSingle 期望的是“系统小端序”的字节数组，所以如果当前系统是小端，需要把 ordered 反转
            if (BitConverter.IsLittleEndian)
                Array.Reverse(ordered); // 变成小端顺序传入 ToSingle

            return BitConverter.ToSingle(ordered, 0);
        }

        private void ParseWriteRegistersWithFloat(byte[] buffer, PModels model)
        {
            if (buffer == null || buffer.Length < 11) return;

            ushort startAddress = (ushort)((buffer[2] << 8) | buffer[3]);
            // ushort registerCount = (ushort)((buffer[4] << 8) | buffer[5]); // 可用但非必须
            byte byteCount = buffer[6];

            if (byteCount < 4) return;

            // 数据区通常从索引7开始取4字节为一个 float
            float raw = ParseModbusFloat(buffer, 7, swapWords: true); // <- 注意：这里默认采用 word-swap

            // 使用 decimal 做四舍五入再转回 float，保证显示稳定的两位小数
            float value = (float)Math.Round((decimal)raw, 2, MidpointRounding.AwayFromZero);

            string st = value.ToString("F2");
            switch (startAddress)
            {
                case 0x0000:
                    model.Temperature = st;
                    break;

                case 0x0002:
                    model.HumidityRatio = st;
                    break;

                case 0x0004:
                    model.Humidity = st;
                    break;

                default:
                    // 其他寄存器按需处理
                    break;
            }
        }

        #endregion 解析方法
    }
}