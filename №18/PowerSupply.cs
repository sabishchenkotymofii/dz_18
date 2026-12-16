using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class PowerSupply : ComputerComponent
    {
        public int power;
        public PowerSupply(string name, double cost, int power) : base(name, cost)
        {
            this.power = power;
        }
    }
}
