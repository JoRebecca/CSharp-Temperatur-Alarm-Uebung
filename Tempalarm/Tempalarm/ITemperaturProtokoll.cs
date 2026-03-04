using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace Tempalarm
{
    public interface ITemperaturProtokoll
    {
        void LogTemperatur(string sensorName, float temperatur, DateTime zeit);
        void LogAlarm(string sensorName, float temperatur, DateTime zeit);

    }
}
