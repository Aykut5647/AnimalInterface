using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalKingdom
{
    public class Cat:Animal
    {
        public Cat(string name, int age) : base(name, age)
        {
        }
        public virtual string MakeNoise() => $"Meow!";
        public virtual string MakeTrick() => "No trick for you! I'm too lazy!";
    }
}
