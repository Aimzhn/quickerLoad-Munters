using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Model
{
    public class DataMapping
    {
        public string? FunctionCode { get; set; }
        public string? FunctionName { get; set; }
        public int Address { get; set; }
        public string? DataType { get; set; } // UINT16, FLOAT, 等
        public double Value { get; set; }
    }
}