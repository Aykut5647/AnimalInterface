using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalKingdom2
{
    public class Dog:IAnimal
    {
        public string MakeNoise() => "Woof!";
        public string MakeTrick() => "Hold my paw, human!";
        public string Performance() => $"{MakeNoise()}, {MakeTrick()}";
    }
}
