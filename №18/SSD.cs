using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class SSD : ComputerComponent
    {
        public int amount;
        public SSD(string name, double cost, int amount) : base(name, cost)
        {
            this.amount = amount;
        }
    }
}
