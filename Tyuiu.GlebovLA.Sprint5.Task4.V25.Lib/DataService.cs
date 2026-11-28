using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GlebovLA.Sprint5.Task4.V25.Lib
{
    public class DataService : ISprint5Task4V25
    {
        public double LoadFromDataFile(string path)
        {
            string data = File.ReadAllText(path);
            double x = double.Parse(data.Trim().Replace('.', ','));

            double result = (Math.Pow(x, 4) + Math.Cos(x)) * Math.Sin(x);

            return Math.Round(result, 3);
        }
    }
}