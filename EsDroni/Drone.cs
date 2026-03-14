using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal abstract class Drone:IVolante
    {
        private int id;
        public int Id
        {
            get { return id; }
            private set
            {
                if (value < 0)
                    throw new Exception("id non valido");
                id = value; 
            }
        }
        public string Marca { get; private set; }

        private int autonomiaBatteria;
        public int AutonomiaBatteria
        {
            get { return autonomiaBatteria; }
            private set 
            {
                if (value < 0||value>100)
                    throw new Exception("Autonomia batteria non valida");
                autonomiaBatteria = value;
            }
        }

        public Drone(int id, string marca, int autonomiaBatteria)
        { 
            Id=id;
            Marca=marca;
            AutonomiaBatteria=autonomiaBatteria;
        }

        public string Decolla()
        {
            if (AutonomiaBatteria < 20)
                throw new BatteriaScaricaException("Batteria insufficente");
            return string.Format("Drone {0} Decollato", Id);
        }

        public string Atterra()
        {
            return string.Format("Drone {0} Atterra", Id);
        }

        public virtual string MostraInfo()
        {
            return string.Format("Id: {0}, Marca: {1}, Autonomia batteria: {2}", Id, Marca, AutonomiaBatteria);
        }
    }
}
