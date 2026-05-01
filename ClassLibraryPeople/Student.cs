using System.Diagnostics.Metrics;

namespace ClassLibraryPeople
{
    public class Student : People
    {
        public int ID_Zalikova { get; set; }
        public string Group { get ; set; }
        public Student(int age, string gender, int height, int weight, string nationality, string religion, string profession, int id_passport, int id_zalikova, string group) : base(age, gender, height, weight, nationality, religion, profession, id_passport)
        {
            ID_Zalikova = id_zalikova;
            Group = group;
        }

        public override void GetInformation()
        {
            base.GetInformation();
            Console.WriteLine($"Номер залікової: {ID_Zalikova}\n" +
                $"Група: {Group}");
        }
    }
}
