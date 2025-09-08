using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace QuickerLoad.Converter
{
    public class AlarmValueToColorConverter : IValueConverter
    {
        private static readonly SolidColorBrush ErrorBrush = new SolidColorBrush(Color.FromRgb(255, 92, 92));   // 红色
        private static readonly SolidColorBrush WarningBrush = new SolidColorBrush(Color.FromRgb(255, 165, 0));  // 橙色
        private static readonly SolidColorBrush NormalBrush = new SolidColorBrush(Color.FromRgb(0, 230, 118));   // 绿色
        private static readonly SolidColorBrush InfoBrush = new SolidColorBrush(Color.FromRgb(79, 195, 247));    // 蓝色
        private static readonly SolidColorBrush UnknownBrush = new SolidColorBrush(Color.FromRgb(128, 222, 234)); // 灰色

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 1. 如果是 bool 类型
            if (value is bool b)
            {
                // true → 报警 → 警告橙色，false → 正常绿色
                return b ? ErrorBrush : NormalBrush;
            }

            // 2. 兼容字符串类型（保留原来的中文报警判断）
            string val = value?.ToString()?.ToLowerInvariant() ?? "";

            // 红色严重异常
            if (val.Contains("故障") || val.Contains("异常") || val.Contains("停机") || val.Contains("过热") ||
                val.Contains("报警") || val.Contains("过流") || val.Contains("压缩机故障") || val.Contains("风机故障") ||
                val.Contains("传感器故障") || val.Contains("温控器错误") || val.Contains("断电") || val.Contains("通信中断") ||
                val.Contains("冷冻水泵故障") || val.Contains("冷却塔故障") || val.Contains("防冻报警") ||
                val.Contains("急停") || val.Contains("短路") || val.Contains("接地故障") || val.Contains("漏电") ||
                val.Contains("电源故障") || val.Contains("配电故障") || val.Contains("继电器故障") ||
                val.Contains("断路器跳闸") || val.Contains("功率异常") || val.Contains("电缆故障") || val.Contains("电气异常"))
            {
                return ErrorBrush;
            }

            // 橙色警告
            if (val.Contains("告警") || val.Contains("预警") || val.Contains("高温") || val.Contains("低温") ||
                val.Contains("高湿") || val.Contains("低湿") || val.Contains("低压") || val.Contains("高压") ||
                val.Contains("过滤器堵塞") || val.Contains("冷媒不足") || val.Contains("运行超时") ||
                val.Contains("频繁启动") || val.Contains("电压偏高") || val.Contains("电压偏低") ||
                val.Contains("电流偏大") || val.Contains("频率异常") || val.Contains("相序错误") ||
                val.Contains("缺相") || val.Contains("电能波动") || val.Contains("电量不足") || val.Contains("供电不稳") ||
                val.Contains("电池电量低") || val.Contains("中性线异常") || val.Contains("浪涌预警") || val.Contains("谐波超限"))
            {
                return WarningBrush;
            }

            // 绿色正常
            if (val.Contains("正常") || val.Contains("完成") || val.Contains("已启动") ||
                val.Contains("运行正常") || val.Contains("就绪") || val.Contains("已完成") || val.Contains("空闲") ||
                val.Contains("电源正常") || val.Contains("供电正常") || val.Contains("三相正常") || val.Contains("电气恢复") ||
                val.Contains("接地良好"))
            {
                return NormalBrush;
            }

            // 蓝色信息
            if (val.Contains("启动中") || val.Contains("运行中") || val.Contains("待机") ||
                val.Contains("切换中") || val.Contains("加载中") || val.Contains("重启中") ||
                val.Contains("解冻中"))
            {
                return InfoBrush;
            }

            // 未知
            return UnknownBrush;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}