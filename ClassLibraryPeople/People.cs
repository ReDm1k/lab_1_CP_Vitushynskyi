using System.Diagnostics.Metrics;
using System.Reflection.Metadata.Ecma335;

namespace ClassLibraryPeople
{
    public class People
    {
        public int Age { get; set; }
        public string Gender { get; set; }
        public int Height { get; set; }
        public int Weight { get; set; }
        public string Nationality { get; set; }
        public string Religion { get; set; }
        public string Profession { get; set; }
        public int ID_Passport { get; set; }

        public People(int age, string gender, int height, int weight, string nationality, string religion, string profession, int id_passport)
        {
            Age = age;
            Gender = gender;
            Height = height;
            Weight = weight;
            Nationality = nationality;
            Religion = religion;
            Profession = profession;
            ID_Passport = id_passport;    
        }

        public double GetIndexWeigth() // Отриманння індексу тіла
        {
            double index = Math.Round((Weight * 10000) / Math.Pow(Height, 2), 2) ;

            Console.Write($"Ваш індекст становить - {index} --> ");

            switch (index)
            {
                case < 18.5:
                    Console.WriteLine("Cвідчить про недостатню вагу");
                    break;
                case < 25:
                    Console.WriteLine("Eквівалент нормальної маси тіла");
                    break;
                case < 30:
                    Console.WriteLine("Вказує на наявність зайвої ваги");
                    break;
                case > 30:
                    Console.WriteLine("Є ознакою ожиріння");
                    break;
            }

            return index;
        }

        public virtual void GetInformation()
        {
            Console.Write($"Вік: {Age}\n" +
                $"Стать: {Gender}\n" +
                $"Зріст: {Height}\n" +
                $"Вага: {Weight}\n" +
                $"Національність: {Nationality}\n" +
                $"Релігія: {Religion}\n" +
                $"Професія: {Profession}\n" +
                $"Пастортні дані: {ID_Passport}\n");
        }
    }
}
