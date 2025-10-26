using HomeTask3.Models;

class Program
{
    static void Main(string[] args)
    {
        Dog dog1 = new Dog("Rex", 4, "Hav-Hav", "German Shepherd");
        Dog dog2 = new Dog("", -3, "", "");

        Cat cat1 = new Cat("Misty", 3, "Meow", "White");
        Cat cat2 = new Cat("", 0, "Meow", "");

        Bird bird1 = new Bird("Tweety", 1, "Cik-Cik", 15.5);
        Bird bird2 = new Bird("Sky", 2, "Chirp", -5);


        Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };

        foreach (var animal in animals)
        {
            if (animal is Dog d) d.GetInfo();
            else if (animal is Cat c) c.GetInfo();
            else if (animal is Bird b) b.GetInfo();
            Console.WriteLine(new string('-', 50));
        }
    }
}















