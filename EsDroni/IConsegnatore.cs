using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EsDroni
{
    internal interface IConsegnatore
    {
        string ConsegnaPacco(string destinazione);
    }
}
