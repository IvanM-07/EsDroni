using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal class DroneRicognizione:Drone
    {
        public DroneRicognizione(int id, string marca, int autonomiaBatteria)
            : base(id, marca, autonomiaBatteria)
        { }

        public string ScattaFoto()
        {
            return string.Format("Drone {0} Ha scattato una foto", Id);
        }

        public override string MostraInfo()
        {
            return base.MostraInfo() + "Drone Ricognizione";
        }
    }
}
