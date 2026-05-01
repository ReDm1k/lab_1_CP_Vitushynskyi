using ClassLibraryPeople;
using System.Text;

namespace ShowCase
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            People people = new People(20, "Чоловік", 175, 55, "Українець", "Християнин", "Програміст", 554612);
            people.GetInformation();
            double mass = people.GetIndexWeigth();
            Console.WriteLine();

            Student student = new Student(22, "Жінка", 160, 51, "Американка", "Християнин", "Журналіст", 554832, 45645, "СН-42");
            student.GetInformation();
            mass = student.GetIndexWeigth();
            Console.WriteLine();

            Worker worker = new Worker(28, "Чоловік", 191, 78, "Українець", "Християнин", "Будівельна справа", 133612, "Під.-1", "Керівник");
            worker.GetInformation();
            mass = worker.GetIndexWeigth();
            Console.WriteLine();

            Console.WriteLine("Натисніть Enter, щоб вийти...");
            Console.ReadLine();
        }
    }
}
