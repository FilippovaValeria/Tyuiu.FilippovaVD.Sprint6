using tyuiu.cources.programming.interfaces.Sprint6;

namespace Tyuiu.FilippovaVD.Sprint6.Task3.V5.Lib
{
    public class DataService : ISprint6Task3V5
    {
        public int[,] Calculate(int[,] matrix)
        {
            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            int[,] resultMatrix = (int[,])matrix.Clone();

            for (int i = 0; i < rows - 1; i++)
            {
                for (int j = 0; j < rows - i - 1; j++)
                {
                    if (resultMatrix[j, 2] > resultMatrix[j + 1, 2])
                    {
                        int temp = resultMatrix[j, 2];
                        resultMatrix[j, 2] = resultMatrix[j + 1, 2];
                        resultMatrix[j + 1, 2] = temp;
                    }
                }
            }

            return resultMatrix;
        }
    }
}