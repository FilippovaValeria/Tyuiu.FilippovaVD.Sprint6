using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task4.V20.Lib
{
    public class DataService : ISprint6Task4V20
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 3 * x - 1;
                double value = 0;

                if (denominator != 0)
                {
                    value = (Math.Sin(x) - 2.0 * x) / denominator + Math.Sin(x) - 3.0 * x + 2.0;
                    value = Math.Round(value, 2);
                }
                else
                {
                    value = 0;
                }

                result[index] = value;
                index++;
            }

            return result;
        }
    }
}
