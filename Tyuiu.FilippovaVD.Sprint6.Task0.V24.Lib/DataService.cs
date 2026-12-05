using System;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task0.V24.Lib
{
    public class DataService : ISprint6Task0V24
    {
        public double Calculate(int x)
        {
            double result = Math.Pow(x - 1, 3 * x + 1);
            return Math.Round(result, 3);
        }
    }
}
