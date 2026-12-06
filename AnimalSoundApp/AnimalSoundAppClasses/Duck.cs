using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSoundAppClasses
{
    public class Duck : Animal
    {
        public Duck()
        {
            Species = "Duck";
        }

        public override string MakeSound()
        {
            return "Quack quack!";
        }
    }
}
