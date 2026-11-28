using System;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task5.V14.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task5.V14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка файлов                                                  *");
            Console.WriteLine("* Задание #5                                                              *");
            Console.WriteLine("* Вариант #14                                                             *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Найти факториал наибольшего целого числа, которое делится на 3, в файле.*");
            Console.WriteLine("* Полученный результат вывести на консоль.                                *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            string folderPath = @"C:\DataSprint5";
            string filePath = @"C:\DataSprint5\InPutDataFileTask5V14.txt";

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "5 12 18 7 24 9");
            }

            Console.WriteLine($"* Путь к файлу: {filePath}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            DataService ds = new DataService();
            double res = ds.LoadFromDataFile(filePath);

            Console.WriteLine($"* Факториал наибольшего числа, кратного 3: {res}");
            Console.ReadKey();
        }
    }
}