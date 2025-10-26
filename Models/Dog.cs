namespace HomeTask3.Models
{
    public class Dog : Animal
    {
        public string Breed { get; private set; }

        public Dog(string name, int age, string sound, string breed)
            : base(name, age, sound)
        {
            CheckBreed(breed);
        }

        public bool CheckBreed(string breed)
        {
            if (string.IsNullOrWhiteSpace(breed))
            {
                Breed = "Mixed";
                return false;
            }
            Breed = breed;
            return true;
        }

        public void GetInfo()
        {
            Console.WriteLine($"[DOG] Name: {Name}, Age: {Age}, Breed: {Breed}, Sound: {Sound}");
        }
    }

}

