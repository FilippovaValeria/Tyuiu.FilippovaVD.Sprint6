using Tyuiu.FilippovaVD.Sprint6.Task3.V5.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task3.V5.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] matrix = {
                { 30, -20,   7,  -8,   9 },
                { 32,  17, -14,  -7,  33 },
                { 19, -19, -13,  14, -20 },
                { 11,  30,  -1,  26,   6 },
                { 30, -15, -20,  -5,  15 }
            };

            int[,] res = ds.Calculate(matrix);

            Assert.AreEqual(-20, res[0, 2]);
            Assert.AreEqual(-14, res[1, 2]);
            Assert.AreEqual(-13, res[2, 2]);
            Assert.AreEqual(-1, res[3, 2]);
            Assert.AreEqual(7, res[4, 2]);
        }
    }
}
