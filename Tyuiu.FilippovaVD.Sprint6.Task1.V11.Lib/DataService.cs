using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task1.V11.Lib
{
    public class DataService : ISprint6Task1V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int count = stopValue - startValue + 1;
            double[] result = new double[count];
            int index = 0;

            for (int x = startValue; x <= stopValue; x++)
            {
                double denominator = Math.Sin(x) + 3;
                double value = 0;

                if (denominator != 0)
                {
                    value = (5.0 * x + 2.5) / denominator + 2.0 * x + Math.Cos(x);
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
