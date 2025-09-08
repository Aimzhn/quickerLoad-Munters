using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace QuikerLoad.Converter
{
    public class DataConverter
    {
        private static bool[] previousState1 = new bool[16]; // 用于跟踪上一个状态
        private static bool[] previousState2 = new bool[16]; // 用于跟踪上一个状态
        private static bool[] previousState3 = new bool[16]; // 用于跟踪上一个状态
        private static bool[] previousState4 = new bool[16]; // 用于跟踪上一个状态
        private static bool[] previousState5 = new bool[16]; // 用于跟踪上一个状态

        /// <summary>
        /// 一个short的状态灯
        /// </summary>
        /// <param name="parameter">short类型参数</param>
        /// <returns>状态灯颜色</returns>
        public static Color BoorDataToColor(short parameter)
        {
            return parameter switch
            {
                0 => Color.White,

                1 => Color.Green,

                _ => Color.Red,
            };
        }

        /// <summary>
        /// 一个位的状态灯
        /// </summary>
        /// <param name="BitArry">传如一个short数据</param>
        /// <param name="ReadBit">short数据的读取位置</param>
        /// <returns>状态灯颜色</returns>
        public static Color BitStateLight(ushort BitArry, int ReadBit)
        {
            bool[] data = WordToBits(BitArry);
            return data[ReadBit] switch
            {
                false => Color.White,

                true => Color.White,
            };
        }

        /// <summary>
        /// 设备状态灯
        /// </summary>
        /// <param name="DeviceState">设备状态</param>
        /// <returns>状态灯颜色</returns>
        public static Color DeviceStateLight(short DeviceState)
        {
            return DeviceState switch
            {
                0 => Color.White,

                1 => Color.Green,

                2 => Color.Red,

                3 => Color.Blue,

                _ => Color.Black
            };
        }

        /// <summary>
        /// 压缩机状态
        /// </summary>
        /// <param name=" _compressorState">压缩机状态</param>
        /// <returns>返回压缩机状态</returns>
        public static string CompressorState(ushort _compressorState)
        {
            return _compressorState switch
            {
                0 => "关机",

                1 => "平台1",

                3 => "平台2",

                4 => "平台3",

                5 => "平台4",

                6 => "升频",

                7 => "降频",

                8 => "正常运行",

                _ => " ",
            };
        }

        /// <summary>
        /// 冷机状态
        /// </summary>
        /// <param name="_chillerState">传入冷机状态数据</param>
        /// <returns>返回冷机状态字符串</returns>
        public static string ChillerState(ushort _chillerState)
        {
            return _chillerState switch
            {
                0 => "待机",

                1 => "制冷",

                2 => "制热",

                _ => "除霜",
            };
        }

        /// <summary>
        /// 位状态告警
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <param name="AlarmName">定义告警名称</param>
        /// <returns>返回告警名称+时间</returns>
        public static string BitAlarm1State(ushort BitArry, int ReadBit, string? AlarmName)
        {
            string temp = "";
            bool[] data = WordToBits(BitArry);
            bool currentState = data[ReadBit]; // 当前状态
            if (currentState && !previousState1[ReadBit])// 如果当前状态为1，但之前状态为0
            {
                temp = AlarmName + "---出现";
            }
            else if (!currentState && previousState1[ReadBit]) // 如果当前状态为0，但之前状态为1
            {
                temp = AlarmName + "---消除";
            }
            previousState1[ReadBit] = currentState; // 更新上一个状态
            return temp;
        }

        /// <summary>
        /// 位状态告警
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <param name="AlarmName">定义告警名称</param>
        /// <returns>返回告警名称+时间</returns>
        public static string BitAlarm2State(ushort BitArry, int ReadBit, string? AlarmName)
        {
            string temp = "";
            bool[] data = WordToBits(BitArry);
            bool currentState = data[ReadBit]; // 当前状态
            if (currentState && !previousState2[ReadBit])// 如果当前状态为1，但之前状态为0
            {
                temp = AlarmName + "---出现";
            }
            else if (!currentState && previousState2[ReadBit]) // 如果当前状态为0，但之前状态为1
            {
                temp = AlarmName + "---消除";
            }
            previousState2[ReadBit] = currentState; // 更新上一个状态
            return temp;
        }

        /// <summary>
        /// 位状态告警
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <param name="AlarmName">定义告警名称</param>
        /// <returns>返回告警名称+时间</returns>
        public static string BitAlarm3State(ushort BitArry, int ReadBit, string? AlarmName)
        {
            string temp = "";
            bool[] data = WordToBits(BitArry);
            bool currentState = data[ReadBit]; // 当前状态
            if (currentState && !previousState3[ReadBit])// 如果当前状态为1，但之前状态为0
            {
                temp = AlarmName + "---出现";
            }
            else if (!currentState && previousState3[ReadBit]) // 如果当前状态为0，但之前状态为1
            {
                temp = AlarmName + "---消除";
            }
            previousState3[ReadBit] = currentState; // 更新上一个状态
            return temp;
        }

        /// <summary>
        /// 位状态告警
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <param name="AlarmName">定义告警名称</param>
        /// <returns>返回告警名称+时间</returns>
        public static string BitAlarm4State(ushort BitArry, int ReadBit, string? AlarmName)
        {
            string temp = "";
            bool[] data = WordToBits(BitArry);
            bool currentState = data[ReadBit]; // 当前状态
            if (currentState && !previousState4[ReadBit])// 如果当前状态为1，但之前状态为0
            {
                temp = AlarmName + "---出现";
            }
            else if (!currentState && previousState4[ReadBit]) // 如果当前状态为0，但之前状态为1
            {
                temp = AlarmName + "---消除";
            }
            previousState4[ReadBit] = currentState; // 更新上一个状态
            return temp;
        }

        /// <summary>
        /// 位状态告警
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <param name="AlarmName">定义告警名称</param>
        /// <returns>返回告警名称+时间</returns>
        public static string BitAlarm5State(ushort BitArry, int ReadBit, string? AlarmName)
        {
            string temp = "";
            bool[] data = WordToBits(BitArry);
            bool currentState = data[ReadBit]; // 当前状态
            if (currentState && !previousState5[ReadBit])// 如果当前状态为1，但之前状态为0
            {
                temp = AlarmName + "---出现";
            }
            else if (!currentState && previousState5[ReadBit]) // 如果当前状态为0，但之前状态为1
            {
                temp = AlarmName + "---消除";
            }
            previousState5[ReadBit] = currentState; // 更新上一个状态
            return temp;
        }

        /// <summary>
        /// 读取位开关量状态
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <returns>返回开关量状态</returns>
        public static string SwitchState(ushort BitArry, int ReadBit)
        {
            string Temp;
            bool[] data = WordToBits(BitArry);
            if (data[ReadBit])
            {
                Temp = "断开";
            }
            else
            {
                Temp = "闭合";
            }
            return Temp;
        }

        /// <summary>
        /// 将 Modbus RTU 响应中的位数据部分解析为布尔列表（适用于功能码 01 和 02）
        /// </summary>
        /// <param name="response">Modbus 从站的完整响应字节数组</param>
        /// <param name="requestedCount">原始请求中所需读取的位数</param>
        /// <returns>返回按位解析的布尔状态列表</returns>
        public static List<bool> ConvertToBoolList(byte[] response, int requestedCount)
        {
            // 响应的第3个字节表示数据字节数（不含功能码、地址码和CRC）
            int byteCount = response[2];

            // 从响应中提取出数据部分，从第4个字节开始，长度为 byteCount
            byte[] dataBytes = response.Skip(3).Take(byteCount).ToArray();

            // 创建一个用于存储布尔值的列表
            List<bool> result = new List<bool>();

            // 遍历每个字节，将其每一位转换为布尔值（低位在前，bit0 是第一个）
            foreach (byte b in dataBytes)
            {
                for (int i = 0; i < 8; i++)
                {
                    bool bitValue = (b & (1 << i)) != 0;
                    result.Add(bitValue);
                }
            }

            // 只返回请求数量对应的布尔值（忽略多余位）
            return result.Take(requestedCount).ToList();
        }

        /// <summary>
        /// 读取位开关量状态
        /// </summary>
        /// <param name="BitArry">传入16位数据</param>
        /// <param name="ReadBit">读取相应的位</param>
        /// <returns></returns>
        public static string PartState(ushort BitArry, int ReadBit)
        {
            string Temp;
            bool[] data = WordToBits(BitArry);
            if (data[ReadBit])
            {
                Temp = "开";
            }
            else
            {
                Temp = "关";
            }
            return Temp;
        }

        /// <summary>
        /// 一个字转成16位
        /// </summary>
        /// <param name="word">一个字长度</param>
        /// <returns>16位bool数组</returns>

        public static bool[] WordToBits(ushort word)
        {
            bool[] result = new bool[16];
            for (int i = 0; i < 16; i++)
            {
                result[i] = ((word >> i) & 1) == 1;
            }
            return result;
        }

        /// <summary>
        ///将byte数组的两个索引合成一个short的一个索引
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ushort[] BytesToUshort(byte[] data)
        {
            var result = new List<ushort>();
            if (data.Length == 8 && data[1] == 0x06)
            {
                // 功能码 06 的响应帧结构：返回的是写入确认地址和值
                ushort address = (ushort)((data[2] << 8) + data[3]);
                ushort value = (ushort)((data[4] << 8) + data[5]);
                result.Add(address);
                result.Add(value);
            }
            else if (data.Length == 7 && data[1] == 0x03 && data[2] == 0x02)
            {
                // 功能码 03 读一个保持寄存器返回的数据帧（7字节）
                ushort singleValue = (ushort)((data[3] << 8) + data[4]);
                result.Add(singleValue);
            }
            else if ((data.Length == 7) && (data[1] == 0x03 || data[1] == 0x04))
            {
                ushort value = (ushort)((data[3] << 8) + data[4]);
                result.Add(value);
            }
            else
            {
                // 读功能码（03/04）结构：从数据字节开始是纯数据，每两个字节一个值
                for (int i = 3; i < data.Length; i += 2)
                {
                    ushort DataArray = (ushort)((data[i] << 8) + data[i + 1]);
                    result.Add(DataArray);
                }
            }
            return result.ToArray(); //将 List<ushort> 转换为 ushort[]
        }

        /// <summary>
        /// 将十进制转换为带一位小数点的字符串（单位：°C）
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string DecimalToSingle(ushort data)
        {
            string st = ((short)data / 10.0).ToString("0.0") + "°C";
            return st;
        }

        /// <summary>
        /// 将十进制转换为带一位小数点的字符串(不带单位)
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string DecimalToFloat(ushort data)
        {
            string st = ((short)data / 10.0).ToString("0.0");
            return st;
        }

        /// <summary>
        /// Ushort转字符串，单位kPa
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string UshortToString(ushort data)
        {
            string st = data.ToString() + "kPa";
            return st;
        }

        /// <summary>
        /// Ushort转字符串，无单位
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string UshortToDatabaseString(ushort data)
        {
            string st = data.ToString();
            return st;
        }
    }
}