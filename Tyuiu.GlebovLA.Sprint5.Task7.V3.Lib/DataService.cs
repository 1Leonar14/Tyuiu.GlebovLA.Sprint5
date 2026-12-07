using System;
using System.IO;
using tyuiu.cources.programming.interfaces.Sprint5;

namespace Tyuiu.GlebovLA.Sprint5.Task7.V3.Lib
{
    public class DataService : ISprint5Task7V3
    {
        public string LoadDataAndSave(string path)
        {
            string content = File.ReadAllText(path);
            string newContent = "";

            foreach (char c in content)
            {
                if (!((c >= 'А' && c <= 'Я') ||
                      (c >= 'а' && c <= 'я') ||
                      c == 'Ё' || c == 'ё'))
                {
                    newContent += c;
                }
            }

            string outPath = Path.Combine(Path.GetTempPath(), "OutPutDataFileTask7V3.txt");

            File.WriteAllText(outPath, newContent);

            return outPath;
        }
    }
}