namespace AnimalKingdom2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAnimal animal0 = new Dog();
            IAnimal animal1 = new Cat();
            IAnimal animal2 = new Dog();
            IAnimal animal3 = new Cat();
            Trainer trainer0 = new Trainer(animal0);
            Trainer trainer1 = new Trainer(animal1);

            animal0.MakeNoise();
            animal1.MakeNoise();
            animal0.MakeTrick();
            animal1.MakeTrick();
            animal0.Performance();
            animal1.Performance();
            trainer1.Make();
            trainer0.Make();
            animal2.Performance();
            animal3.Performance();
        }
    }
}
