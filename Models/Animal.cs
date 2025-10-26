using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeTask3.Models
{
    public class Animal
    {
        public string Name { get; private set; }
        public int Age { get; private set; }
        public string Sound { get; private set; }

        public Animal(string name, int age, string sound)
        {
            CheckName(name);
            CheckAge(age);
            CheckSound(sound);
        }

        public bool CheckName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                Name = "Unknown";
                return false;
            }
            Name = name;
            return true;
        }

        public bool CheckAge(int age)
        {
            if (age <= 0)
            {
                Age = 1;
                return false;
            }
            Age = age;
            return true;
        }

        public bool CheckSound(string sound)
        {
            if (string.IsNullOrWhiteSpace(sound))
            {
                Sound = "...";
                return false;
            }
            Sound = sound;
            return true;
        }

        public void GetInfo()
        {
            Console.WriteLine($"[ANIMAL] Name: {Name}, Age: {Age}, Sound: {Sound}");
        }
    }
}




