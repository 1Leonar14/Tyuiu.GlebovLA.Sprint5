using System;
using System.IO;
using Tyuiu.GlebovLA.Sprint5.Task7.V3.Lib;

namespace Tyuiu.GlebovLA.Sprint5.Task7.V3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Спринт #5 | Выполнил: Глебов Л. А. | ПКТб-26-1";

            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* Спринт #5                                                               *");
            Console.WriteLine("* Тема: Обработка файлов                                                  *");
            Console.WriteLine("* Задание #7                                                              *");
            Console.WriteLine("* Вариант #3                                                              *");
            Console.WriteLine("* Выполнил: Глебов Леонид Александрович | ПКТб-26-1                       *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* УСЛОВИЕ:                                                                *");
            Console.WriteLine("* Удалить все русские буквы из файла.                                     *");
            Console.WriteLine("* Полученный результат сохранить в OutPutDataFileTask7V3.txt.             *");
            Console.WriteLine("***************************************************************************");
            Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");

            string folderPath = @"C:\DataSprint5";
            string filePath = Path.Combine(folderPath, "InPutDataFileTask7V3.txt");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            if (!File.Exists(filePath))
            {
                File.WriteAllText(filePath, "abcАБВ123приветDEFЁё");
            }

            Console.WriteLine($"* Путь к файлу: {filePath}");
            Console.WriteLine($"* Содержимое файла: {File.ReadAllText(filePath)}");
            Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");

            DataService ds = new DataService();
            string res = ds.LoadDataAndSave(filePath);

            Console.WriteLine($"* Путь к итоговому файлу: {res}");
            Console.WriteLine($"* Содержимое файла: {File.ReadAllText(res)}");
            Console.ReadKey();
        }
    }
}