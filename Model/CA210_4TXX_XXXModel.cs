using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuickerLoad.Model
{
    public class CA210_4TXX_XXXModel
    {
        public string? FunctionCode { get; set; }
        public double SetValue { get; set; }
        public int TransmissionFactor { get; set; }
        public string? Description { get; set; }
        public string? Address { get; set; }  // 新增 Address 属性
        public int TransmissionValue { get; set; }  // 新增 Address 属性
    }
}