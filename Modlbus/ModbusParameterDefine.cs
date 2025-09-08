using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Modlbus
{
    public class ModbusParameterDefine
    {
        public enum FuctionCode
        {
            /// <summary>
            /// Read Coil Status (FC01)
            /// </summary>
            Read01 = 0x01,

            /// <summary>
            /// Read Coil Status (FC01)
            /// </summary>
            Read02 = 0x02,

            /// <summary>
            /// Read holding register (FC03)
            /// </summary>
            Read03 = 0x03,

            /// <summary>
            /// Read input register (FC04)
            /// </summary>
            Read04 = 0x04,

            /// <summary>
            /// write holding register (FC06)
            /// </summary>
            Write06 = 0x06,

            /// <summary>
            /// write multiple holding register (FC10)
            /// </summary>
            Write10 = 0x10,
        }
    }
}