using System.IO;
using Tyuiu.FilippovaVD.Sprint6.Task6.V29.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task6.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCollectTextFromFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestTask6.txt");
            File.WriteAllText(path, "Hello world! This is a simple test with letter i.");

            string res = ds.CollectTextFromFile(path);

            string wait = "This is simple with i";

            Assert.AreEqual(wait, res);

            File.Delete(path);
        }
    }
}
