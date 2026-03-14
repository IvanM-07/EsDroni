using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal class Flotta
    {
        private List<IVolante> elenco;

        public Flotta()
        { 
            elenco= new List<IVolante>();
        }

        public void AggiungiDrone(Drone d)
        {
            elenco.Add(d);
        }

        public string Missione()
        {
            foreach (IVolante v in elenco)
            {
                try
                {
                    v.Decolla();
                }
                catch(BatteriaScaricaException b)
                {
                    return b.Message;
                }
            }
            return "Missione Finita";
        }

        
    }
}
