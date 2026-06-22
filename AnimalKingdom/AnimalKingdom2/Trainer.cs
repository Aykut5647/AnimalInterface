using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace AnimalKingdom2
{
    public class Trainer
    {
        protected IAnimal entity;
        public Trainer(IAnimal entity)
        {
            this.entity = entity;
        }
        public string Make() => $"{this.entity.Performance()}";
    }
}
