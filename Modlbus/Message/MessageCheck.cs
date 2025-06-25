using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Modlbus.Message
{
    public class MessageCheck
    {
        /// <summary>
        /// CRC16校验
        /// </summary>
        /// <param name="data">被校验的数据</param>
        /// <returns>CRC16校验结果,低位在前,高位在后</returns>
        public static byte[] CRC16(byte[] data)
        {
            int DataLenth = data.Length;
            if (DataLenth > 0)
            {
                ushort crc = 0xFFFF;
                for (int i = 0; i < DataLenth; i++)
                {
                    crc = (ushort)(crc ^ (data[i]));
                    for (int j = 0; j < 8; j++)
                    {
                        crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1);
                    }
                }
                byte hi = (byte)((crc & 0xFF00) >> 8);
                byte lo = (byte)(crc & 0x00FF);
                // return BitConverter.IsLittleEndian ? new byte[] { lo, hi } : new byte[] { hi, lo }; 简写为以下
                return BitConverter.IsLittleEndian ? new[] { lo, hi } : new[] { hi, lo };
            }
            return new byte[] { 0, 0 };
        }
    }
}