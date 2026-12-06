using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSoundAppClasses
{
    public class Dog : Animal
    {
        public Dog()
        {
            Species = "Dog";
        }

        public override string MakeSound()
        {
            return "Woof woof!";
        }
    }
}
