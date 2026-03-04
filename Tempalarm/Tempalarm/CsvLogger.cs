using CsvHelper;
using System.Globalization;
using System.IO;

namespace Tempalarm
{
    public class CsvLogger : ITemperaturProtokoll
    {
        private readonly string _dateiPfad = @"C:\Users\OlzemJ\Desktop\protokoll.csv";

        public CsvLogger(string dateiPfad)
        {
            _dateiPfad = dateiPfad;

            // Kopfzeile erstellen, falls Datei nicht existiert
            if (!File.Exists(_dateiPfad))
            {
                using var writer = new StreamWriter(_dateiPfad);
                using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);
                csv.WriteField("Typ");
                csv.WriteField("Sensor");
                csv.WriteField("Temperatur");
                csv.WriteField("Zeit");
                csv.NextRecord();
            }
           
        }

        public void LogTemperatur(string sensorName, float temperatur, DateTime zeit)
        {
            using var writer = new StreamWriter(_dateiPfad, append: true);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteField("Temperatur: ");
            csv.WriteField(sensorName);
            csv.WriteField(temperatur) ;
            csv.WriteField(zeit);
            csv.NextRecord();
        }

        public void LogAlarm(string sensorName, float temperatur, DateTime zeit)
        {
            using var writer = new StreamWriter(_dateiPfad, append: true);
            using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

            csv.WriteField("ALARM");
            csv.WriteField(sensorName);
            csv.WriteField(temperatur);
            csv.WriteField(zeit);
            csv.NextRecord();
        }
    }
}
