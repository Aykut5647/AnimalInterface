namespace AnimalKingdom
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Animal animal0 = new Cat("Kiki", 1);
            Animal animal1 = new Dog("Bobi", 3);

            animal0.MakeNoise();
            animal0.MakeTrick();
            animal1.MakeNoise();
            animal1.MakeTrick();
        }
    }
}
