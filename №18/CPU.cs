using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class CPU : ComputerComponent
    {
        public int frequency;
        public CPU(string name, double cost, int frequency) : base(name, cost)
        {
            this.frequency = frequency;
        }
    }
}
