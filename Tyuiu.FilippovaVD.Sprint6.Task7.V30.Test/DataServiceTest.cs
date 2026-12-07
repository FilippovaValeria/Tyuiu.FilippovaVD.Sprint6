using System.IO;
using Tyuiu.FilippovaVD.Sprint6.Task7.V30.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task7.V30.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMatrix()
        {
            DataService ds = new DataService();

            string path = Path.Combine(Path.GetTempPath(), "TestTask7.csv");
            File.WriteAllText(path, "4;1;2\n5;3;4\n4;5;6");

            int[,] res = ds.GetMatrix(path);

            Assert.AreEqual(4, res[0, 0]); 
            Assert.AreEqual(8, res[1, 0]); 
            Assert.AreEqual(4, res[2, 0]); 

            File.Delete(path);
        }
    }
}
