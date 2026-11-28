using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GlebovLA.Sprint5.Task5.V14.Lib
{
    public class DataService : ISprint5Task5V14
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] strings = text.Split(new char[] { ' ', ',', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int maxNumber = int.MinValue;
            bool found = false;

            foreach (string str in strings)
            {
                if (double.TryParse(str.Trim().Replace('.', ','), out double value))
                {
                    int intValue = (int)value;
                    if (intValue % 3 == 0)
                    {
                        if (intValue > maxNumber)
                        {
                            maxNumber = intValue;
                            found = true;
                        }
                    }
                }
            }

            if (!found)
            {
                return 0;
            }

            double factorial = 1.0;
            for (int i = 2; i <= maxNumber; i++)
            {
                factorial *= i;
            }

            return Math.Round(factorial, 3);
        }
    }
}