using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tempalarm
{
    public  class Sensoren : ITemperaturProtokoll
    {
        public delegate void KühlstörungEventHandler(Sensoren sender, float temperatur);
        public event KühlstörungEventHandler Kühlstörung;


        private float [] temperatur;
        public string Name { get; set; }

        public float[] Temperatur
        {
            get { return temperatur; }
            set { temperatur = value;
               
            }
        }
        private bool isImAlarm= false;
        private ITemperaturProtokoll log;
        
        public Sensoren(string name,float[] temperatur, ITemperaturProtokoll log)
        {
            Name = name;
            Temperatur = temperatur;
            this.log = log;
        }

        public void CheckTemp()
        {
            foreach (float temp in Temperatur)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{Name} : {temp}" );

                log?.LogTemperatur(Name, temp, DateTime.Now);
                Thread.Sleep(500);

                bool kritisch = temp > -2 || temp < -14;

                if (kritisch && !isImAlarm)
                {
                    isImAlarm = true;

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Die Temperatur beträgt{temp} und ist somit in ienm kritischen Bereich.");
                    Kühlstörung?.Invoke(this,temp);
                    log?.LogTemperatur(Name, temp, DateTime.Now);
                    Thread.Sleep(500);
                }
                else if(!kritisch) { isImAlarm = false; }
            }
            Console.WriteLine("Logdatei wurde erstellt");
        }
        public void LogTemperatur(string sensorName, float temperatur, DateTime zeit) { }
        public void LogAlarm(string sensorName, float temperatur, DateTime zeit) { }

    }
}
