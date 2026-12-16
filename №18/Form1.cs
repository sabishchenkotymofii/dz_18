using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _18
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            PowerSupply powerSupply = new PowerSupply("power supply", 15,200);
            Motherboard motherboard = new Motherboard("motherboard", 200);
            
            CPU cpu = new CPU("cpu", 150, 5000);
            motherboard.AddedComponent(cpu);

            GPU gpu = new GPU("gpu", 500, 4);
            motherboard.AddedComponent(gpu);

            RAM ram2 = new RAM("ram", 200, 32);
            motherboard.AddedComponent(ram2);
            RAM ram1 = new RAM("ram", 200, 32);
            motherboard.AddedComponent(ram1);

            SSD ssd = new SSD("ssd", 150, 2);
            motherboard.AddedComponent(ssd);


            Computer computer = new Computer(powerSupply, motherboard);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
