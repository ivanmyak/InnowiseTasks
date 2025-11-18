using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Classes
{
    internal class BattleDroid
    {
        public string Model { get; set; }
        public AIModule Brain { get; set; }

        public BattleDroid ShallowClone() => (BattleDroid)this.MemberwiseClone();

        public BattleDroid DeepClone()
        {
            BattleDroid battleDroid = new BattleDroid()
            {
                Model = this.Model,
                Brain = new AIModule() { Version = this.Brain.Version }
            };
            return battleDroid;
        }

        public override string ToString()
        {
            return $"{Model}\tv{Brain.Version}";
        }

    }
}
