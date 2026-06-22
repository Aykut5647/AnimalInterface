using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AnimalKingdom
{
    public class Dog:Animal
    {
        public Dog(string name, int age) : base(name, age)
        {
        }
        public virtual string MakeNoise() => $"Woof!";
        public virtual string MakeTrick() => "Hold my paw, human!";
    }
}
