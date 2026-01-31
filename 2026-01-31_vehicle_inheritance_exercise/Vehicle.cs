using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    abstract internal class Vehicle
    {
        protected string Name { get; set; } = "Unknown";
        protected bool EngineRunning { get; set; } = false;

        public Vehicle()
        {
            InitializeName();
        }

        public void StartEngine()
        {
            if (EngineRunning)
            {
                Console.WriteLine($"{Name} engine is already on");
            }
            else
            {
                EngineRunning = true;
                Console.WriteLine($"{Name} engine started");
            }
        }

        public void StopEngine()
        {
            if (EngineRunning)
            {
                EngineRunning = false;
                Console.WriteLine($"{Name} engine stopped");
            }
            else
            {
                Console.WriteLine($"{Name} engine is already off");
            }
        }

        abstract protected void InitializeName();
    }
}
