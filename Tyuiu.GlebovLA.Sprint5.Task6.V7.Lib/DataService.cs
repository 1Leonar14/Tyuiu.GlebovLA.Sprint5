using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GlebovLA.Sprint5.Task6.V7.Lib
{
    public class DataService : ISprint5Task6V7
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            int count = 0;

            foreach (char c in text)
            {
                if (c >= 'a' && c <= 'z')
                {
                    count++;
                }
            }

            return count;
        }
    }
}