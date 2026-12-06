using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task2.V29.Lib
{
    public class DataService : ISprint6Task2V29
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = 2 * x - 1;
                double value = 0;

                if (denominator != 0)
                {
                    value = (2.0 * Math.Cos(x) + 2.0) / denominator + Math.Cos(x) - 5.0 * x + 3.0;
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
