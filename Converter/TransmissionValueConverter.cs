using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace QuickerLoad.Converter
{
    public class TransmissionValueConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            //// values[0] = SetValue (string)
            //// values[1] = TransmissionFactor (string)
            //if (values.Length == 2 &&
            //    values[0] is double setValue &&
            //    values[1] is int factor)
            //{
            //    return ((int)(setValue * factor)).ToString();  // 设定值是浮动型，倍率是整数，计算时将倍率自动转换为浮动类型
            //}

            #region 旧版代码

            //if (values == null || values.Length != 2 || values[0] == null || values[1] == null)
            //{
            //    return Binding.DoNothing;
            //}

            //if (double.TryParse(values[0]?.ToString(), out double setValue) &&
            //    int.TryParse(values[1]?.ToString(), out int factor))
            //{
            //    return ((int)(setValue * factor)).ToString();
            //}

            #endregion 旧版代码

            if (values == null || values.Length != 2)
                return string.Empty;

            var setValueObj = values[0];
            var factorObj = values[1];

            if (setValueObj == null || factorObj == null)
                return string.Empty;

            // 判断设定值，如果是空字符串或者无法解析成 double，就返回空
            if (setValueObj is string setValueStr)
            {
                if (string.IsNullOrWhiteSpace(setValueStr))
                    return string.Empty;

                if (!double.TryParse(setValueStr, out double setValue))
                    return string.Empty;

                if (factorObj is int factor)
                {
                    return ((int)(setValue * factor)).ToString();
                }
            }
            else if (setValueObj is double setValueDouble && factorObj is int factorInt)
            {
                // 设定值是 double 类型
                return ((int)(setValueDouble * factorInt)).ToString();
            }

            return string.Empty;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException(); // 不需要反向转换
        }
    }
}