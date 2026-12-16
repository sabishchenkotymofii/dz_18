using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class GPU : ComputerComponent
    {
        public int amount;
        public GPU(string name, double cost, int amount) : base(name, cost)
        {
            this.amount = amount;
        }
    }
}
