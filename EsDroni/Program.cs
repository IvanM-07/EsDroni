using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Flotta flotta = new Flotta();

            DroneConsegna drc= new DroneConsegna(10, "dga", 13);
            DroneRicognizione drr= new DroneRicognizione(12, "pluto", 40);

            flotta.AggiungiDrone(drc);
            flotta.AggiungiDrone(drr);

            Console.WriteLine(drc.ConsegnaPacco("mornago"));
            Console.WriteLine(drr.ScattaFoto());

            Console.WriteLine(drc.MostraInfo());
            Console.WriteLine(drr.MostraInfo());

            Console.WriteLine(flotta.Missione()); 
        }
    }
}
