using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GarbageCollection.Classes
{
    internal class GarbageDemo
    {
        public string Name { get; set; }

        public GarbageDemo()
        {
            Console.WriteLine($"Empty создан!");
        }
        public GarbageDemo(string name)
        {
            Name = name;
            Console.WriteLine($"{Name} создан!");
        }
        ~GarbageDemo()
        {
            Console.WriteLine($"*** {Name} УНИЧТОЖЕН сборщиком мусора! ***");
        }
    }
}
