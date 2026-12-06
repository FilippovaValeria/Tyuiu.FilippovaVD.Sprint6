using Tyuiu.FilippovaVD.Sprint6.Task4.V20.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task4.V20.Test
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
            Assert.AreEqual(17.27, res[0], 0.01);
        }
    }
}