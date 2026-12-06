using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalSoundAppClasses
{
    // No object can be created from Animal directly
    public abstract class Animal
    {
        public string Name { get; set; }
        public string Species { get; set; }

        // every animal has to override this method
        public abstract string MakeSound();

        public string GetInfo()
        {
            return $"{Species} - {Name}";
        }
    }
}
