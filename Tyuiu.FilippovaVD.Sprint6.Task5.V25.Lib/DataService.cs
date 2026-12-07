using System;
using System.IO;
using System.Globalization;
using System.Collections.Generic;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task5.V25.Lib
{
    public class DataService : ISprint6Task5V25
    {
        public double[] LoadFromDataFile(string path)
        {
            string[] lines = File.ReadAllLines(path);
            List<double> numbers = new List<double>();

            foreach (string line in lines)
            {
                string[] parts = line.Split(new char[] { ' ', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string part in parts)
                {
                    string normalized = part.Replace(',', '.');
                    if (double.TryParse(normalized, CultureInfo.InvariantCulture, out double num))
                    {
                        if (Math.Abs(num) > 0.000001)
                        {
                            numbers.Add(Math.Round(num, 3)); 
                        }
                    }
                }
            }

            return numbers.ToArray();
        }
    }
}
