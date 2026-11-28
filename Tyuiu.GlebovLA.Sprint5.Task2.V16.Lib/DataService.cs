using System;
using System.IO;
using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GlebovLA.Sprint5.Task2.V16.Lib
{
    public class DataService : ISprint5Task2V16
    {
        public string SaveToFileTextData(int[,] array)
        {
            int rows = array.GetLength(0);
            int cols = array.GetLength(1);

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (array[i, j] > 0)
                    {
                        array[i, j] = 1;
                    }
                    else if (array[i, j] < 0)
                    {
                        array[i, j] = 0;
                    }
                }
            }

            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask2.csv");
            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    sb.Append(array[i, j]);
                    if (j < cols - 1)
                    {
                        sb.Append(";");
                    }
                }
                if (i < rows - 1)
                {
                    sb.AppendLine();
                }
            }

            File.WriteAllText(path, sb.ToString());

            return path;
        }
    }
}