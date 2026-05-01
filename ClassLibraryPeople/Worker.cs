

using System.Text.RegularExpressions;

namespace ClassLibraryPeople
{
    public class Worker : People
    {
        public string Pidrozdil { get; set; }
        public string Position { get; set; }
        public Worker(int age, string gender, int height, int weight, string nationality, string religion, string profession, int id_passport, string pidrozdil, string position) : base(age, gender, height, weight, nationality, religion, profession, id_passport)
        {
            Pidrozdil = pidrozdil;
            Position = position;
        }

        public override void GetInformation()
        {
            base.GetInformation();
            Console.WriteLine($"Підрозділ: {Pidrozdil}\n" +
                $"Позиція: {Position}");
        }
    }
}
