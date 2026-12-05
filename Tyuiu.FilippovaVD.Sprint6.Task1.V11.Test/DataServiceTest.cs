using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.FilippovaVD.Sprint6.Task1.V11.Lib;

namespace Tyuiu.FilippovaVD.Sprint6.Task1.V11.Test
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

            Assert.AreEqual(-15.40, res[0], 0.01);
        }
    }
}
