
namespace HomeTask3.Models
{
    public class Cat : Animal
    {
        public string Color { get; private set; }

        public Cat(string name, int age, string sound, string color)
            : base(name, age, sound)
        {
            SetColor(color);
        }

        public bool SetColor(string color)
        {
            if (string.IsNullOrWhiteSpace(color))
            {
                Color = "Gray";
                return false;
            }
            Color = color;
            return true;
        }

        public void GetInfo()
        {
            System.Console.WriteLine($"[CAT] Name: {Name}, Age: {Age}, Color: {Color}, Sound: {Sound}");
        }
    }



}
