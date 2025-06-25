using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Converter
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
            for (int i = 3; i < data.Length; i += 2)
            {
                ushort DataArray = (ushort)((data[i] << 8) + data[i + 1]);
                result.Add(DataArray);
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