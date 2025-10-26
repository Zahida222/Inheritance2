namespace HomeTask3.Models
{
    public class Bird : Animal
    {
        public double WingLength { get; private set; }

        public Bird(string name, int age, string sound, double wingLength)
            : base(name, age, sound)
        {
            SetWingLength(wingLength);
        }

        public bool SetWingLength(double wingLength)
        {
            if (wingLength <= 0)
            {
                WingLength = 10;
                return false;
            }
            WingLength = wingLength;
            return true;
        }

        public void GetInfo()
        {
            System.Console.WriteLine($"[BIRD] Name: {Name}, Age: {Age}, Wing Length: {WingLength} cm, Sound: {Sound}");
        }
    }

}
