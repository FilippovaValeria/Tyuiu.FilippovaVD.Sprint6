using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task7.V30.Lib
{
    public class DataService : ISprint6Task7V30
    {
        public int[,] GetMatrix(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;

            string[] firstLine = lines[0].Split(';');
            int cols = firstLine.Length;

            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(';');
                for (int j = 0; j < cols; j++)
                {
                    matrix[i, j] = Convert.ToInt32(parts[j]);
                }
            }

            for (int i = 0; i < rows; i++)
            {
                if (matrix[i, 0] != 4)
                {
                    matrix[i, 0] = 8;
                }
            }

            return matrix;
        }

        public void SaveMatrix(int[,] matrix, string path)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);
            string textToSave = "";

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    textToSave += matrix[i, j];
                    if (j < cols - 1) textToSave += ";";
                }
                textToSave += Environment.NewLine;
            }

            File.WriteAllText(path, textToSave);
        }
    }
}
