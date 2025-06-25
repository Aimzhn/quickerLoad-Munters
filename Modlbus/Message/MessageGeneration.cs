using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuickerLoad.Modlbus;
using QuickerLoad.ViewModels;

namespace QuickerLoad.Modlbus.Message
{
    public class MessageGeneration
    {
        /// <summary>
        /// 读取信息发送报文
        /// </summary>
        /// <param name="Node">从机地址</param>
        /// <param name="fuctionCode">功能码</param>
        /// <param name="ReadStartAddr">读开始地址</param>
        /// <param name="ReadLength">读取长度</param>
        /// <returns>返回读取报文数组</returns>
        public static byte[] ReadSendMessage(int Node, ModbusParameterDefine.FuctionCode fuctionCode, ushort ReadStartAddr, ushort ReadLength)
        {
            List<byte> temp = new();
            temp.Add((byte)Node);
            temp.Add((byte)fuctionCode);
            byte[] start = BitConverter.GetBytes(ReadStartAddr);
            byte[] count = BitConverter.GetBytes(ReadLength);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(start);
                Array.Reverse(count);
            }
            temp.AddRange(start);
            temp.AddRange(count);
            temp.AddRange(MessageCheck.CRC16(temp.ToArray()));
            return temp.ToArray();
        }

        /// <summary>
        /// 写发送报文
        /// </summary>
        /// <param name="Node">从机地址</param>
        /// <param name="fuctionCode">功能码</param>
        /// <param name="WriteAddr">写入地址</param>
        /// <param name="WriteValue">写入值</param>
        /// <returns>返回写报文数组</returns>
        public static byte[] WriteSendMessage(int Node, ModbusParameterDefine.FuctionCode fuctionCode, ushort WriteAddr, ushort WriteValue)
        {
            List<byte> temp = new();
            temp.Add((byte)Node);
            temp.Add((byte)fuctionCode);
            byte[] start = BitConverter.GetBytes(WriteAddr);
            byte[] count = BitConverter.GetBytes(WriteValue);
            if (BitConverter.IsLittleEndian)
            {
                Array.Reverse(start);
                Array.Reverse(count);
            }
            temp.AddRange(start);
            temp.AddRange(count);
            temp.AddRange(MessageCheck.CRC16(temp.ToArray()));
            return temp.ToArray();
        }

        public static byte[] MultiWriteSendMessage(int node, ModbusParameterDefine.FuctionCode functionCode, ushort startAddress, ushort[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentException("写入数据不能为空", nameof(values));

            List<byte> frame = new();

            // 设备地址
            frame.Add((byte)node);

            // 功能码 (0x10)
            frame.Add((byte)functionCode);

            // 起始地址（高字节在前）
            byte[] addressBytes = BitConverter.GetBytes(startAddress);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(addressBytes);
            frame.AddRange(addressBytes);

            // 寄存器数量（= 写入值数量），每个寄存器 2 字节（高字节在前）
            ushort registerCount = (ushort)values.Length;
            byte[] countBytes = BitConverter.GetBytes(registerCount);
            if (BitConverter.IsLittleEndian)
                Array.Reverse(countBytes);
            frame.AddRange(countBytes);

            // 字节计数（寄存器数量 × 2）
            frame.Add((byte)(registerCount * 2));

            // 写入数据（每个寄存器2字节，先高后低）
            foreach (ushort val in values)
            {
                byte[] valueBytes = BitConverter.GetBytes(val);
                if (BitConverter.IsLittleEndian)
                    Array.Reverse(valueBytes);
                frame.AddRange(valueBytes);
            }

            // CRC16 校验（低字节在前，高字节在后）
            byte[] crc = MessageCheck.CRC16(frame.ToArray());
            frame.AddRange(crc);

            return frame.ToArray();
        }
    }
}