using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _18
{
    internal class Motherboard : ComputerComponent
    {
        public GPU gpu;
        public SSD ssd1;
        public SSD ssd2;
        public RAM ram1;
        public RAM ram2;
        public RAM ram3;
        public RAM ram4;
        public CPU cpu;

        public Motherboard(string name, double cost) : base(name, cost)
        {
        }
        public void AddedComponent(ComputerComponent computerComponent)
        {
            if (computerComponent is CPU)
            {
                this.cpu = (CPU)computerComponent;
            }
            if (computerComponent is RAM)
            {
                if (this.ram1 is null) 
                {
                    this.ram1 = (RAM)computerComponent;    
                } else if (this.ram2 is null)
                {
                    this.ram2 = (RAM)computerComponent;
                }
                else if (this.ram3 is null) 
                {
                    this.ram3 = (RAM)computerComponent;    
                } else if (this.ram4 is null)
                {
                    this.ram4 = (RAM)computerComponent;
                }
            }
            if (computerComponent is GPU)
            {
                this.gpu = (GPU)computerComponent;
            }
            if (computerComponent is SSD)
            {
                if (this.ssd1 is null)
                {
                    this.ssd1 = (SSD)computerComponent;
                }
                else if (this.ssd2 is null)
                {
                    this.ssd2 = (SSD)computerComponent;
                }
            }
           

        }
    }
}
