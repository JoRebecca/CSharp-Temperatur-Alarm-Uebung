using System.Text;

namespace Tempalarm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding= Encoding.UTF8;
            
            Random rnd = new Random();
            float[] werte = new float[12];
            for(int i=0; i<werte.Length; i++)
            {
                werte[i] = rnd.Next(-16, -1);
            }
            string desktop= Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            ITemperaturProtokoll log = new CsvLogger(Path.Combine(desktop,"protokoll.csv"));

            Sensoren s = new Sensoren("Sensor1",werte, log);
                                                        
            s.Kühlstörung += Kühlalarm;
            s.Kühlstörung += AlarmEmail;
            s.CheckTemp();



        }
        public static void Kühlalarm(Sensoren sender, float temperatur)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"Alarm! Sensor {sender.Name} hat die Temperatur{temperatur}.");
            Thread.Sleep(1000);
        }
        public static void AlarmEmail(Sensoren sender, float temperatur)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Email wurde versandt!");
        }
    }
}
