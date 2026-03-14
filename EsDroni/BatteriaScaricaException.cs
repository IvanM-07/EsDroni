using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal class BatteriaScaricaException:Exception
    {
        public BatteriaScaricaException(string msg) 
            :base(msg)
        { }
    }
}
