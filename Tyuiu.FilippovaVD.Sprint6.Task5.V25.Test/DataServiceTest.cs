using System.IO;
using Tyuiu.FilippovaVD.Sprint6.Task5.V25.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task5.V25.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidLoadFromDataFile()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestInTask5.txt");
            File.WriteAllText(path, "1.5 0 -2 3.14159 0 0 7");

            double[] res = ds.LoadFromDataFile(path);

            Assert.AreEqual(4, res.Length);
            Assert.AreEqual(1.5, res[0]);
            Assert.AreEqual(-2.0, res[1]);
            Assert.AreEqual(3.142, res[2]);
            Assert.AreEqual(7.0, res[3]);

            File.Delete(path);
        }
    }
}
