using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace App.Classes
{
    internal class Motorcycle : Vehicle
    {
        public void PopWheelie()
        {
            Console.WriteLine($"{Name} popping off");
        }

        protected override void InitializeName()
        {
            Name = "Motorcycle";
        }
    }
}
