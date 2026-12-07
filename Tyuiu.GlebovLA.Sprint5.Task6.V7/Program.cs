using System;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task6.V7.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task6.V7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка файлов                                                  *");
            Console.WriteLine("* Задание #6                                                              *");
            Console.WriteLine("* Вариант #7                                                              *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                        *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Найти количество строчных латинских букв в заданной строке.              *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            string folderPath = @"C:\DataSprint5";
            string filePath = Path.Combine(folderPath, "InPutDataFileTask6V7.txt");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "abcABC123defDEF");
            }

            Console.WriteLine($"* Путь к файлу: {filePath}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            DataService ds = new DataService();
            int res = ds.LoadFromDataFile(filePath);

            Console.WriteLine($"* Количество строчных латинских букв: {res}");
            Console.ReadKey();
        }
    }
}