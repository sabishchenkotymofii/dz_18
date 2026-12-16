using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Computer
    {
        public PowerSupply powerSupply;
        public Motherboard motherboard;
        public Computer(PowerSupply powerSupply, Motherboard motherboard)
        {
            this.powerSupply = powerSupply;
            this.motherboard = motherboard;
        }


    }
}
