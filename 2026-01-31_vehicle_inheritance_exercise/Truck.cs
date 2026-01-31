using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace App.Classes
{
    internal class Truck : Vehicle
    {
        public void LoadCargo()
        {
            Console.WriteLine($"{Name} cargo loaded");
        }

        protected override void InitializeName()
        {
            Name = "Truck";
        }
    }
}
