using ClassLibraryPeople;

namespace ClassPeopleTest
{
    [TestClass]
    public class ClassTest
    {
        [TestMethod]
        public void TestPeopleInit()
        {
            People people = new People(20, "man", 175, 55, "Ukrainian", "Christian", "Programmier", 554612);

            Assert.AreEqual("Ukrainian", people.Nationality);
        }

        [TestMethod]
        public void TestPeopleCalc()
        {
            People people = new People(20, "man", 175, 55, "Ukrainian", "Christian", "Programmier", 554612);

            Assert.AreEqual(17.96, people.GetIndexWeigth());
        }

        [TestMethod]
        public void TestStudentInit()
        {
            Student student = new Student(20, "man", 175, 55, "Ukrainian", "Christian", "Programmier", 554612, 44584, "SN-41");

            Assert.IsNotNull(student.Height);
        }

        [TestMethod]
        public void TestWorkerInit()
        {
            Worker worker = new Worker(20, "man", 175, 55, "Ukrainian", "Christian", "Programmier", 554612, "pidrozdil-1", "SN-41");

            Assert.AreNotEqual("pidrozdil-2", worker.Pidrozdil);
        }
    }
}
