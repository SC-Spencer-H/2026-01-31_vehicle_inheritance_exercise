using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    internal class Car : Vehicle
    {
        public void PlayRadio()
        {
            Console.WriteLine($"{Name} radio playing");
        }

        protected override void InitializeName()
        {
            Name = "Car";
        }
    }
}
