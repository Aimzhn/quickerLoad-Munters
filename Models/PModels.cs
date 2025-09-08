using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuikerLoad.Models
{
    public partial class PModels : ObservableObject
    {
        [ObservableProperty]
        public string humidity = "";

        [ObservableProperty]
        public string temperature = "";

        [ObservableProperty]
        public string humidityRatio = "";

        [ObservableProperty]
        public bool alarmState;

        [ObservableProperty]
        public string highHumidityAlarm = "正常";

        [ObservableProperty]
        public string highTempertaureAlarm = "正常";

        [ObservableProperty]
        public string highHumidityRatio = "正常";
    }
}