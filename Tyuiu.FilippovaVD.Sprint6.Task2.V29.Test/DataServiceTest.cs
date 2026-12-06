using Tyuiu.FilippovaVD.Sprint6.Task2.V29.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task2.V29.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidGetMassFunction()
        {
            DataService ds = new DataService();
            int start = -5;
            int stop = 5;

            double[] res = ds.GetMassFunction(start, stop);

            Assert.AreEqual(11, res.Length);

            Assert.AreEqual(0.0, res[5], 0.01);
        }
    }
}