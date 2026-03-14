using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal class DroneConsegna:Drone, IConsegnatore
    {
        public DroneConsegna(int id, string marca, int autonomiaBatteria)
            : base(id, marca, autonomiaBatteria)
        { }

        public string ConsegnaPacco(string destinazione)
        {
            return string.Format("Drone {0} Consegna", Id);
        }

        public override string MostraInfo()
        {
            return base.MostraInfo() + "Drone Consegna";
        }
    }
}
